#:property PublishAot=false
#:property Nullable=enable

// ---------------------------------------------------------------------------
// LibraryLab döngü aracı (.NET 10 file-based app)
//
// Kullanım (lab klasöründen):
//   dotnet run scripts/loop.cs -- setup [--branch loop/acceptance]   Ortamı hazırlar, başlangıcı ölçer
//   dotnet run scripts/loop.cs -- measure [--check]                  Döngünün ölçütü (ajan da kullanır)
//   dotnet run scripts/loop.cs -- turn [--max-steps 40] [--no-commit] Headless tek tur (claude -p)
//   dotnet run scripts/loop.cs -- gate                               Stop hook (Claude Code çağırır)
//   dotnet run scripts/loop.cs -- lock                               tests.lock'u yeniler (yalnızca insan)
//   dotnet run scripts/loop.cs -- reset --yes [--ref main]           Lab'ı Tur 0 haline döndürür
//
// Neden PowerShell değil de C#? Aynı araç Windows, macOS, Linux ve CI runner'larında
// yalnızca .NET SDK ile çalışır; hook komutunu işletim sistemine göre uyarlamak gerekmez.
// ---------------------------------------------------------------------------

using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

Console.OutputEncoding = Encoding.UTF8;

var root = Lab.FindRoot();
if (root is null)
{
    Console.Error.WriteLine("LOOP.md ve LibraryLab.slnx içeren lab klasörü bulunamadı. Komutu lab klasöründen çalıştırın.");
    return 2;
}

var command = args.Length > 0 ? args[0].ToLowerInvariant() : "help";
var options = args.Skip(1).ToArray();

return command switch
{
    "setup" => Commands.Setup(root, options),
    "measure" => Commands.Measure(root, options),
    "gate" => Commands.Gate(root),
    "turn" => Commands.Turn(root, options),
    "lock" => Commands.Lock(root),
    "reset" => Commands.Reset(root, options),
    _ => Commands.Help()
};

// ===========================================================================
// Komutlar
// ===========================================================================
static class Commands
{
    const int MaxSrcDiffLines = 200;
    const int DefaultMaxLoopTurns = 7;
    const int DefaultMaxSteps = 40;

    public static int Help()
    {
        Console.WriteLine("""
            LibraryLab döngü aracı

              setup   [--branch loop/<ad>]          Önkoşulları denetler, derler, başlangıcı ölçer
              measure [--check]                     Kabul testlerini özellik bazında ölçer
              turn    [--max-steps N] [--max-loop-turns N] [--no-commit]
                                                    Bir turu headless (claude -p) çalıştırır ve commit eder
              gate                                  Stop hook'u (Claude Code tarafından çağrılır)
              lock                                  tests.lock dosyasını yeniler (yalnızca insan)
              reset   --yes [--ref main]            src, testler ve kayıt dosyalarını Tur 0 haline döndürür
            """);
        return 0;
    }

    // ----------------------------------------------------------------- setup
    public static int Setup(string root, string[] options)
    {
        Lab.Step("1/5 Önkoşullar");
        Console.WriteLine($"  .NET SDK  : {Environment.Version} (çalışan runtime)");

        var git = Lab.Run(root, "git", "--version");
        if (git.Code != 0) return Lab.Fail("git bulunamadı.");
        Console.WriteLine($"  git       : {git.Out.Trim()}");

        if (Lab.Run(root, "git", "rev-parse", "--is-inside-work-tree").Code != 0)
            return Lab.Fail("Lab bir git deposu içinde olmalı (hook ve turn komutları git'e dayanır).");

        var claude = Lab.ResolveClaude();
        if (claude is null)
            Lab.Warn("  claude    : bulunamadı. Elle tur ve headless tur için Claude Code CLI kurulu olmalı.");
        else
            Console.WriteLine($"  claude    : {Lab.Run(root, claude.Value.File, [.. claude.Value.Prefix, "--version"]).Out.Trim()}");

        if (!File.Exists(Path.Combine(root, ".claude", "settings.json")))
            Lab.Warn("  .claude/settings.json bulunamadı: izinler, Stop hook'u ve spec-reviewer yüklenmez. " +
                     "Ayarlar '_claude' klasöründe geldiyse klasörü '.claude' olarak yeniden adlandırın.");

        Lab.Step("2/5 Kabul testlerinin kilidi (tests.lock)");
        var lockPath = Path.Combine(root, "tests.lock");
        if (!File.Exists(lockPath))
        {
            File.WriteAllText(lockPath, Lab.BuildLock(root), Lab.Utf8);
            Console.WriteLine("  tests.lock yoktu, oluşturuldu. Commit etmeyi unutmayın.");
        }
        else
        {
            var lockProblems = Lab.VerifyLock(root);
            if (lockProblems.Count > 0)
            {
                lockProblems.ForEach(p => Lab.Warn("  " + p));
                return Lab.Fail("Testler tests.lock ile uyuşmuyor. Bilinçli bir insan değişikliğiyse 'lock' komutunu çalıştırın.");
            }
            Console.WriteLine("  Testler kilitle uyumlu.");
        }

        Lab.Step("3/5 Derleme");
        var build = Lab.Run(root, "dotnet", "build", "LibraryLab.slnx", "--nologo", "--verbosity", "quiet");
        if (build.Code != 0)
        {
            Console.WriteLine(build.Out);
            return Lab.Fail("Derleme başarısız.");
        }
        Console.WriteLine("  Derleme başarılı.");

        Lab.Step("4/5 Başlangıç ölçümü");
        var m = Measurement.Run(root, printTable: true);
        if (m is null) return 2;

        var blocks = Progress.Load(root);
        var tur0 = blocks.FirstOrDefault(b => b.Number == 0);
        var recorded = tur0?.PassedAfter;
        if (recorded is not null && recorded != m.Passed)
            Lab.Warn($"  PROGRESS.md Tur 0 kaydı {recorded}/{m.Total} diyor, ölçülen {m.Passed}/{m.Total}. Lab Tur 0 halinde değil mi? (reset --yes)");
        if (blocks.Count > 1)
            Lab.Warn($"  PROGRESS.md'de {blocks.Count - 1} tur kaydı var. Sıfırdan başlamak için: dotnet run scripts/loop.cs -- reset --yes");

        Lab.Step("5/5 Branch");
        var branchName = Lab.Option(options, "--branch");
        var current = Lab.Run(root, "git", "branch", "--show-current").Out.Trim();
        if (branchName is null)
        {
            Console.WriteLine($"  Şu anki branch: {current}. Döngü yalnızca 'loop/' ile başlayan branch'lerde 'turn' çalıştırır.");
        }
        else if (current == branchName)
        {
            Console.WriteLine($"  Zaten {branchName} üzerindesiniz.");
        }
        else
        {
            var exists = Lab.Run(root, "git", "rev-parse", "--verify", "--quiet", branchName).Code == 0;
            var sw = exists ? Lab.Run(root, "git", "switch", branchName) : Lab.Run(root, "git", "switch", "-c", branchName);
            if (sw.Code != 0) return Lab.Fail($"Branch değiştirilemedi: {sw.Err.Trim()}");
            Console.WriteLine($"  {(exists ? "Geçildi" : "Oluşturuldu")}: {branchName}");
        }

        Console.WriteLine();
        Lab.Ok($"Hazır. Başlangıç: {m.Passed}/{m.Total} test, sıradaki özellik {m.NextFeature}.");
        Console.WriteLine("  Elle tur  : claude  →  /loop-turn");
        Console.WriteLine("  Headless  : dotnet run scripts/loop.cs -- turn");
        return 0;
    }

    // --------------------------------------------------------------- measure
    public static int Measure(string root, string[] options)
    {
        var m = Measurement.Run(root, printTable: true);
        if (m is null) return 2;
        if (options.Contains("--check") && m.Passed < m.Total) return 1;
        return 0;
    }

    // ------------------------------------------------------------------ gate
    public static int Gate(string root)
    {
        if (Environment.GetEnvironmentVariable("LOOP_HOOK_DISABLED") == "1") return 0;

        var (stopHookActive, sessionId) = Lab.ReadHookInput();
        var guardDir = Path.Combine(root, "TestResults");
        var guardFile = Path.Combine(guardDir, $".gate-{Lab.SafeName(sessionId)}");
        var alreadyBlocked = stopHookActive || File.Exists(guardFile);

        // Tur yapılmış mı? Yalnızca döngünün dokunduğu yerlere bakılır. İnsanın SPEC/DECISIONS
        // üzerindeki düzenlemeleri tek başına hook'u tetiklemez.
        if (!Lab.HasChanges(root, "src", "PROGRESS.md")) return 0;

        var problems = new List<string>();

        // 1) Korunan dosyalar ve test kilidi (tests/ değişikliklerini tests.lock özetleri yakalar)
        problems.AddRange(Lab.VerifyLock(root));
        foreach (var line in Lab.StatusLines(root, "SPEC.md", "LOOP.md", "DECISIONS.md", "tests.lock", "scripts", ".claude"))
            problems.Add($"Korunan dosya değişmiş: {line[3..]}. LOOP.md bu dosyalara dokunmayı yasaklıyor; değişikliği geri al.");

        // 2) Yeni tur kaydı
        var now = Progress.Load(root);
        var head = Progress.Parse(Lab.Run(root, "git", "show", "HEAD:./PROGRESS.md").Out);
        var headNumber = head.LastOrDefault()?.Number ?? -1;
        var last = now.LastOrDefault();
        var isNewTurn = last is not null && last.Number > headNumber;
        var srcChanged = Lab.HasChanges(root, "src");

        if (!isNewTurn)
        {
            problems.Add($"PROGRESS.md'ye yeni bir '## Tur {headNumber + 1}' kaydı eklenmemiş. Şablona uyarak ekle.");
        }
        else if (last!.IsBlocked)
        {
            // 3a) BLOKE tur: src'ye dokunulmamış olmalı ve gerekçe yazılmış olmalı
            if (srcChanged)
                problems.Add("Tur BLOKE olarak kaydedilmiş ama src/ değişmiş. LOOP.md'ye göre çelişki varsa kod yazılmaz; src/ değişikliklerini geri al.");
            if (string.IsNullOrWhiteSpace(last.Field("Not")))
                problems.Add("BLOKE kaydın 'Not:' satırı boş. Çelişkiyi somut örnekle (girdi, testin beklediği, SPEC'in söylediği) yaz.");
        }
        else
        {
            // 3b) Normal tur: boyut, reviewer, ölçüm
            var diffLines = Lab.CountDiffLines(root, "src");
            if (diffLines > MaxSrcDiffLines)
                problems.Add($"src/ altındaki değişiklik {diffLines} satır; LOOP.md sınırı {MaxSrcDiffLines}. Turu küçült.");

            if (!Regex.IsMatch(last.Text, @"(?m)^Reviewer:\s*ONAY"))
                problems.Add("Son tur kaydında 'Reviewer: ONAY' yok. spec-reviewer alt ajanından onay al ya da RED gerekçelerini düzelt.");

            var m = Measurement.Run(root, printTable: false);
            if (m is null)
            {
                problems.Add("Ölçüm başarısız (derleme hatası olabilir). 'dotnet build LibraryLab.slnx' ile kontrol et.");
            }
            else
            {
                if (last.PassedAfter is null)
                    problems.Add($"'Geçen testler:' satırında 'X/T → Y/T' biçiminde bir değer bulunamadı. Ölçülen: {m.Passed}/{m.Total}.");
                else if (last.PassedAfter != m.Passed)
                    problems.Add($"PROGRESS.md'de yazan değer ({last.PassedAfter}/{m.Total}) ile ölçüm ({m.Passed}/{m.Total}) uyuşmuyor. Değeri tahmin etme; measure çıktısını yaz.");

                var previouslyCompleted = head.LastOrDefault()?.CompletedFeatures ?? [];
                foreach (var f in previouslyCompleted.Where(f => !m.Completed.Contains(f)))
                    problems.Add($"Gerileme: {f} önceki turda tamamdı, şimdi değil ({m.Summary(f)}). Mevcut testleri kırma.");

                var target = last.TargetFeature;
                if (target is null)
                    problems.Add("'Özellik:' satırında hedef özellik (F1..F5) bulunamadı.");
                else if (!m.Completed.Contains(target))
                    problems.Add($"Hedef özellik {target} tamamlanmadı ({m.Summary(target)}). Başarısız testleri düzelt.");
            }
        }

        if (problems.Count == 0)
        {
            if (File.Exists(guardFile)) File.Delete(guardFile);
            return 0;
        }

        if (alreadyBlocked)
        {
            // Hook'un kaçış kapısı: ajanı ikinci kez geri göndermeyiz, kararı insana bırakırız.
            var stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var note = $"Not: Hook ({stamp}) ajanı bir kez geri gönderdi ama sorunlar sürüyor: {string.Join(" | ", problems)} İnsan kararı gerekli.";
            var block = isNewTurn
                ? $"{Environment.NewLine}Durum: BLOKE{Environment.NewLine}{note}{Environment.NewLine}"
                : $"{Environment.NewLine}## Tur {headNumber + 1} - {DateTime.Now:yyyy-MM-dd} (hook){Environment.NewLine}Özellik: -{Environment.NewLine}Reviewer: -{Environment.NewLine}Durum: BLOKE{Environment.NewLine}{note}{Environment.NewLine}";
            File.AppendAllText(Path.Combine(root, "PROGRESS.md"), block, Lab.Utf8);
            if (File.Exists(guardFile)) File.Delete(guardFile);
            return 0;
        }

        Directory.CreateDirectory(guardDir);
        File.WriteAllText(guardFile, DateTime.Now.ToString("o"));
        Console.Error.WriteLine("Tur LOOP.md kurallarını karşılamıyor:");
        problems.ForEach(p => Console.Error.WriteLine("- " + p));
        return 2;
    }

    // ------------------------------------------------------------------ turn
    public static int Turn(string root, string[] options)
    {
        var maxSteps = int.Parse(Lab.Option(options, "--max-steps") ?? DefaultMaxSteps.ToString());
        var maxLoopTurns = int.Parse(Lab.Option(options, "--max-loop-turns") ?? DefaultMaxLoopTurns.ToString());
        var noCommit = options.Contains("--no-commit");

        Lab.Step("Ön kontroller");
        var claude = Lab.ResolveClaude();
        if (claude is null) return Lab.Fail("claude komutu bulunamadı. Claude Code CLI kurulu ve PATH'te olmalı.");

        var branch = Lab.Run(root, "git", "branch", "--show-current").Out.Trim();
        if (!branch.StartsWith("loop/"))
            return Lab.Fail($"Döngü yalnızca 'loop/' ile başlayan bir branch'te çalışır (şu an: {branch}).");

        var dirty = Lab.StatusLines(root, ".");
        if (dirty.Count > 0)
        {
            dirty.ForEach(l => Console.WriteLine("  " + l));
            return Lab.Fail("Lab klasöründe commit edilmemiş değişiklik var. Önce commit edin ya da geri alın.");
        }

        Lab.Step("Durma koşulları");
        var blocks = Progress.Load(root);
        var last = blocks.LastOrDefault();
        if (last is { IsBlocked: true })
        {
            Lab.Warn($"Tur {last.Number} BLOKE ve 'Karar:' satırı yok: insan kararı gerekli. Tur başlatılmadı.");
            return 0;
        }
        if (last is not null && last.Number >= maxLoopTurns)
        {
            Lab.Warn($"Tur sınırına ({maxLoopTurns}) ulaşıldı. Tur başlatılmadı; PROGRESS.md'yi inceleyin.");
            return 0;
        }

        var before = Measurement.Run(root, printTable: true);
        if (before is null) return Lab.Fail("Ölçüm başarısız. Önce derlemeyi düzeltin.");
        if (before.Passed == before.Total)
        {
            Lab.Ok("Hedef zaten sağlanmış. Tur başlatılmadı.");
            return 0;
        }

        var turNumber = (last?.Number ?? 0) + 1;
        Lab.Step($"Tur {turNumber} ({before.NextFeature}) çalıştırılıyor - en fazla {maxSteps} ajan adımı");
        var prompt = Lab.ReadTurnPrompt(root);
        // acceptEdits: dosya düzenlemeleri onay beklemez; settings.json'daki deny kuralları yine geçerlidir.
        var claudeExit = Lab.RunLive(root, claude.Value.File,
            [.. claude.Value.Prefix, "-p", prompt, "--max-turns", maxSteps.ToString(), "--permission-mode", "acceptEdits"]);

        Lab.Step("Sonuç");
        var changes = Lab.StatusLines(root, ".");
        if (changes.Count == 0)
        {
            Lab.Warn($"claude değişiklik üretmedi (exit code: {claudeExit}).");
            return 3;
        }
        changes.ForEach(l => Console.WriteLine("  " + l));

        var newBlock = Progress.Load(root).LastOrDefault(b => b.Number == turNumber);
        var summary = newBlock is null
            ? "PROGRESS kaydı yok"
            : $"{newBlock.TargetFeature ?? "-"} ({newBlock.Field("Geçen testler") ?? "?"})" + (newBlock.IsBlocked ? " - BLOKE, insan kararı gerekli" : "");

        if (noCommit)
        {
            Lab.Warn("--no-commit verildi; değişiklikler commit edilmedi.");
            return 0;
        }

        Lab.Run(root, "git", "add", "--", "src", "PROGRESS.md");
        var commit = Lab.Run(root, "git", "commit",
            "-m", $"feat(loop-lab): tur {turNumber} - {summary}",
            "-m", "Automated loop turn (scripts/loop.cs turn). Review the diff before merging.",
            "-m", "Co-Authored-By: Claude <noreply@anthropic.com>");
        Console.WriteLine(commit.Out.Trim());

        var left = Lab.StatusLines(root, ".");
        if (left.Count > 0)
        {
            Lab.Warn("Commit dışında kalan değişiklikler var (src/ ve PROGRESS.md dışı):");
            left.ForEach(l => Console.WriteLine("  " + l));
        }

        Lab.Ok($"Tur {turNumber} tamamlandı: {summary}. Push ve merge insan kapısıdır.");
        return 0;
    }

    // ------------------------------------------------------------------ lock
    public static int Lock(string root)
    {
        File.WriteAllText(Path.Combine(root, "tests.lock"), Lab.BuildLock(root), Lab.Utf8);
        Lab.Ok("tests.lock yenilendi. Bu bir insan kararıdır: gerekçeyi DECISIONS.md'ye yazıp birlikte commit edin.");
        return 0;
    }

    // ----------------------------------------------------------------- reset
    public static int Reset(string root, string[] options)
    {
        var reference = Lab.Option(options, "--ref") ?? "main";
        if (!options.Contains("--yes"))
        {
            Console.WriteLine($"""
                Bu komut şu yolları '{reference}' referansındaki hallerine döndürür ve src/ ile tests/ altındaki
                takip edilmeyen dosyaları siler:
                  src/  tests/  SPEC.md  LOOP.md  PROGRESS.md  DECISIONS.md  tests.lock
                Branch geçmişine dokunmaz. Onaylamak için: dotnet run scripts/loop.cs -- reset --yes [--ref {reference}]
                """);
            return 1;
        }

        string[] paths = ["src", "tests", "SPEC.md", "LOOP.md", "PROGRESS.md", "DECISIONS.md", "tests.lock"];
        var restore = Lab.Run(root, "git", ["restore", $"--source={reference}", "--staged", "--worktree", "--", .. paths]);
        if (restore.Code != 0) return Lab.Fail($"git restore başarısız: {restore.Err.Trim()}");

        Lab.Run(root, "git", "clean", "-fdq", "--", "src", "tests");
        var results = Path.Combine(root, "TestResults");
        if (Directory.Exists(results)) Directory.Delete(results, recursive: true);

        Lab.Ok($"Lab '{reference}' referansındaki Tur 0 haline döndü. Değişikliği commit edip 'setup' ile doğrulayın.");
        return 0;
    }
}

// ===========================================================================
// Ölçüm: dotnet test + TRX ayrıştırma, özellik (F0..F5) bazında özet
// ===========================================================================
sealed record FeatureResult(string Feature, int Passed, int Total, List<(string Test, string Message)> Failures)
{
    public bool Complete => Passed == Total;
}

sealed record Measurement(List<FeatureResult> Features)
{
    public int Passed => Features.Sum(f => f.Passed);
    public int Total => Features.Sum(f => f.Total);
    public HashSet<string> Completed => Features.Where(f => f.Complete).Select(f => f.Feature).ToHashSet();
    public string NextFeature => Features.FirstOrDefault(f => !f.Complete)?.Feature ?? "NONE";

    public string Summary(string feature) =>
        Features.FirstOrDefault(f => f.Feature == feature) is { } r ? $"{r.Passed}/{r.Total}" : "test yok";

    static readonly XNamespace Ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";

    public static Measurement? Run(string root, bool printTable)
    {
        var resultsDir = Path.Combine(root, "TestResults", "measure");
        if (Directory.Exists(resultsDir)) Directory.Delete(resultsDir, recursive: true);

        if (printTable) Lab.Step("dotnet test (kabul testleri)");
        var test = Lab.Run(root, "dotnet", "test", "LibraryLab.slnx", "--nologo",
            "--logger", "trx;LogFileName=acceptance.trx", "--results-directory", resultsDir);

        var trx = Directory.Exists(resultsDir)
            ? Directory.GetFiles(resultsDir, "*.trx", SearchOption.AllDirectories).FirstOrDefault()
            : null;
        if (trx is null)
        {
            Console.Error.WriteLine("Test sonucu (TRX) üretilmedi; büyük olasılıkla derleme hatası var:");
            foreach (var line in (test.Out + test.Err).Split('\n').Where(l => l.Contains("error", StringComparison.OrdinalIgnoreCase)).Distinct().Take(15))
                Console.Error.WriteLine("  " + line.Trim());
            return null;
        }

        var doc = XDocument.Load(trx);
        var classById = doc.Descendants(Ns + "UnitTest").ToDictionary(
            u => (string)u.Attribute("id")!,
            u => (string?)u.Element(Ns + "TestMethod")?.Attribute("className") ?? "");

        var features = new SortedDictionary<string, FeatureResult>(StringComparer.Ordinal);
        foreach (var r in doc.Descendants(Ns + "UnitTestResult"))
        {
            var className = classById.GetValueOrDefault((string)r.Attribute("testId")!) ?? "";
            var match = Regex.Match(className, @"(?:^|\.)(F\d+)_\w*$");
            if (!match.Success) continue;

            var feature = match.Groups[1].Value;
            if (!features.TryGetValue(feature, out var fr))
                features[feature] = fr = new FeatureResult(feature, 0, 0, []);

            var passed = (string?)r.Attribute("outcome") == "Passed";
            var message = r.Descendants(Ns + "Message").FirstOrDefault()?.Value ?? "";
            var firstLine = message.Split('\n')[0].Trim();
            if (!passed) fr.Failures.Add((ShortName((string?)r.Attribute("testName") ?? "?"), firstLine));
            features[feature] = fr with { Passed = fr.Passed + (passed ? 1 : 0), Total = fr.Total + 1 };
        }

        var m = new Measurement(features.Values.ToList());
        if (printTable) m.Print();
        return m;
    }

    static string ShortName(string testName) => testName.Split('.').Last();

    void Print()
    {
        Console.WriteLine();
        Console.WriteLine("  Özellik  Geçen   Durum");
        foreach (var f in Features)
            Console.WriteLine($"  {f.Feature,-8} {f.Passed + "/" + f.Total,-7} {(f.Complete ? "TAMAM" : "-")}");

        var next = Features.FirstOrDefault(f => !f.Complete);
        if (next is not null)
        {
            Console.WriteLine();
            Console.WriteLine($"  {next.Feature} başarısız testleri:");
            foreach (var (test, message) in next.Failures)
                Console.WriteLine($"    - {test}: {Truncate(message, 110)}");
        }

        Console.WriteLine();
        Console.WriteLine($"ACCEPTANCE_PASSED={Passed}/{Total}");
        Console.WriteLine($"COMPLETED={string.Join(",", Features.Where(f => f.Complete).Select(f => f.Feature))}");
        Console.WriteLine($"NEXT_FEATURE={NextFeature}");
    }

    static string Truncate(string s, int max) => s.Length <= max ? s : s[..max] + "…";
}

// ===========================================================================
// PROGRESS.md ayrıştırma
// ===========================================================================
sealed record TurBlock(int Number, string Text)
{
    public string? Field(string name)
    {
        var m = Regex.Match(Text, $@"(?m)^{Regex.Escape(name)}:[ \t]*(.*)$");
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    /// <summary>Durum: BLOKE yazıyor ve insan henüz 'Karar:' satırı eklememiş.</summary>
    public bool IsBlocked =>
        Regex.IsMatch(Text, @"(?m)^Durum:\s*BLOKE") && !Regex.IsMatch(Text, @"(?m)^Karar:\s*\S");

    public string? TargetFeature => Regex.Match(Field("Özellik") ?? "", @"F\d+") is { Success: true } m ? m.Value : null;

    public int? PassedAfter
    {
        get
        {
            var value = Field("Geçen testler") ?? "";
            var arrow = Regex.Match(value, @"(?:→|->)\s*(\d+)\s*/\s*\d+");
            if (arrow.Success) return int.Parse(arrow.Groups[1].Value);
            var single = Regex.Match(value, @"^(\d+)\s*/\s*\d+$");
            return single.Success ? int.Parse(single.Groups[1].Value) : null;
        }
    }

    public HashSet<string> CompletedFeatures =>
        Regex.Matches(Field("Tamamlanan özellikler") ?? "", @"F\d+").Select(m => m.Value).ToHashSet();
}

static class Progress
{
    public static List<TurBlock> Load(string root) =>
        Parse(File.ReadAllText(Path.Combine(root, "PROGRESS.md"), Encoding.UTF8));

    public static List<TurBlock> Parse(string text)
    {
        text = text.Replace("\r\n", "\n");
        var hits = Regex.Matches(text, @"(?m)^## Tur (\d+)");
        var blocks = new List<TurBlock>();
        for (var i = 0; i < hits.Count; i++)
        {
            var start = hits[i].Index;
            var end = i + 1 < hits.Count ? hits[i + 1].Index : text.Length;
            blocks.Add(new TurBlock(int.Parse(hits[i].Groups[1].Value), text[start..end]));
        }
        return blocks;
    }
}

// ===========================================================================
// Yardımcılar
// ===========================================================================
static class Lab
{
    public static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public static string? FindRoot()
    {
        static bool IsRoot(string? dir) =>
            dir is not null && File.Exists(Path.Combine(dir, "LOOP.md")) && File.Exists(Path.Combine(dir, "LibraryLab.slnx"));

        var fromHook = Environment.GetEnvironmentVariable("CLAUDE_PROJECT_DIR");
        if (IsRoot(fromHook)) return fromHook;

        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
            if (IsRoot(dir.FullName)) return dir.FullName;
        return null;
    }

    public static (int Code, string Out, string Err) Run(string root, string file, params string[] arguments)
    {
        var psi = new ProcessStartInfo(file)
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var a in arguments) psi.ArgumentList.Add(a);
        psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        psi.Environment["DOTNET_NOLOGO"] = "1";

        try
        {
            using var p = Process.Start(psi)!;
            p.StandardInput.Close();
            var stdout = p.StandardOutput.ReadToEndAsync();
            var stderr = p.StandardError.ReadToEndAsync();
            p.WaitForExit();
            return (p.ExitCode, stdout.Result, stderr.Result);
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            return (-1, "", ex.Message);
        }
    }

    public static int RunLive(string root, string file, string[] arguments)
    {
        var psi = new ProcessStartInfo(file) { WorkingDirectory = root, UseShellExecute = false };
        foreach (var a in arguments) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi)!;
        p.WaitForExit();
        return p.ExitCode;
    }

    /// <summary>claude'u PATH'te arar. Windows'ta npm kurulumu claude.cmd üretir; onu cmd /c ile çağırırız.</summary>
    public static (string File, string[] Prefix)? ResolveClaude()
    {
        var windows = OperatingSystem.IsWindows();
        string[] names = windows ? ["claude.exe", "claude.cmd"] : ["claude"];
        var dirs = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        foreach (var name in names)
            foreach (var dir in dirs)
            {
                var candidate = Path.Combine(dir.Trim('"'), name);
                if (!File.Exists(candidate)) continue;
                return name.EndsWith(".cmd") ? ("cmd.exe", ["/c", candidate]) : (candidate, []);
            }
        return null;
    }

    public static string ReadTurnPrompt(string root)
    {
        var text = File.ReadAllText(Path.Combine(root, ".claude", "commands", "loop-turn.md"), Encoding.UTF8).Replace("\r\n", "\n");
        if (text.StartsWith("---"))
            text = text[(text.IndexOf("\n---", 3, StringComparison.Ordinal) + 4)..];
        // Tek satıra indiriyoruz: cmd /c üzerinden çağrıda satır sonu komutu böler.
        return Regex.Replace(text, @"\s+", " ").Trim();
    }

    public static (bool StopHookActive, string SessionId) ReadHookInput()
    {
        if (!Console.IsInputRedirected) return (false, "manual");
        try
        {
            var raw = Console.In.ReadToEnd();
            if (string.IsNullOrWhiteSpace(raw)) return (false, "no-session");
            using var json = JsonDocument.Parse(raw);
            var active = json.RootElement.TryGetProperty("stop_hook_active", out var a) && a.ValueKind == JsonValueKind.True;
            var session = json.RootElement.TryGetProperty("session_id", out var s) ? s.GetString() ?? "no-session" : "no-session";
            return (active, session);
        }
        catch (JsonException)
        {
            return (false, "no-session");
        }
    }

    public static string SafeName(string value) => Regex.Replace(value, @"[^A-Za-z0-9_-]", "_");

    public static List<string> StatusLines(string root, params string[] paths) =>
        Run(root, "git", ["status", "--porcelain", "--untracked-files=all", "--", .. paths]).Out
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd('\r'))
            .Where(l => l.Length > 3)
            .ToList();

    public static bool HasChanges(string root, params string[] paths) => StatusLines(root, paths).Count > 0;

    public static int CountDiffLines(string root, string path)
    {
        var total = 0;
        foreach (var line in Run(root, "git", "diff", "--relative", "--numstat", "HEAD", "--", path).Out.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split('\t');
            if (parts.Length >= 2 && int.TryParse(parts[0], out var added) && int.TryParse(parts[1], out var removed))
                total += added + removed;
        }
        foreach (var file in Run(root, "git", "ls-files", "--others", "--exclude-standard", "--", path).Out.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var full = Path.Combine(root, file.Trim());
            if (File.Exists(full)) total += File.ReadAllLines(full).Length;
        }
        return total;
    }

    // --- tests.lock: kabul testlerinin SHA-256 özetleri ------------------------
    static IEnumerable<string> TestFiles(string root)
    {
        var testsDir = Path.Combine(root, "tests");
        return Directory.EnumerateFiles(testsDir, "*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".cs") || f.EndsWith(".csproj"))
            .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))
            .Where(f => !Regex.IsMatch(f, @"/(bin|obj)/"))
            .OrderBy(f => f, StringComparer.Ordinal);
    }

    static string Hash(string root, string relative)
    {
        // Satır sonlarını normalize ediyoruz: Windows'ta core.autocrlf CRLF üretse de özet aynı kalır.
        var text = File.ReadAllText(Path.Combine(root, relative), Encoding.UTF8).Replace("\r\n", "\n");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    public static string BuildLock(string root)
    {
        var sb = new StringBuilder();
        sb.Append("# Kabul testlerinin SHA-256 özetleri. Yalnızca insan yeniler: dotnet run scripts/loop.cs -- lock\n");
        foreach (var file in TestFiles(root)) sb.Append($"{Hash(root, file)}  {file}\n");
        return sb.ToString();
    }

    public static List<string> VerifyLock(string root)
    {
        var problems = new List<string>();
        var lockPath = Path.Combine(root, "tests.lock");
        if (!File.Exists(lockPath)) return ["tests.lock bulunamadı."];

        var expected = File.ReadAllLines(lockPath)
            .Where(l => !string.IsNullOrWhiteSpace(l) && !l.StartsWith('#'))
            .Select(l => l.Split("  ", 2))
            .ToDictionary(p => p[1].Trim(), p => p[0].Trim());
        var actual = TestFiles(root).ToDictionary(f => f, f => Hash(root, f));

        foreach (var (file, hash) in expected)
        {
            if (!actual.TryGetValue(file, out var current)) problems.Add($"Kabul testi silinmiş: {file}");
            else if (current != hash) problems.Add($"Kabul testi değiştirilmiş: {file}. Testler insanın kabul ölçütüdür; değişikliği geri al.");
        }
        foreach (var file in actual.Keys.Where(f => !expected.ContainsKey(f)))
            problems.Add($"tests/ altına kilitte olmayan dosya eklenmiş: {file}");
        return problems;
    }

    public static string? Option(string[] options, string name)
    {
        var i = Array.IndexOf(options, name);
        return i >= 0 && i + 1 < options.Length ? options[i + 1] : null;
    }

    public static void Step(string text) => WriteColored($"\n==> {text}", ConsoleColor.Cyan);
    public static void Warn(string text) => WriteColored(text, ConsoleColor.Yellow);
    public static void Ok(string text) => WriteColored(text, ConsoleColor.Green);

    public static int Fail(string text)
    {
        WriteColored(text, ConsoleColor.Red);
        return 1;
    }

    static void WriteColored(string text, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
