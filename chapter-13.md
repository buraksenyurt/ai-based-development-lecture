<a id="top"></a>

# Bölüm 13: MCP Server'lar ile Çalışmak

<!-- nav:top:start -->
[← Bölüm 12](chapter-12.md#top) · [İçindekiler](README.md#top) · [Bölüm 14 →](chapter-14.md#top)
<!-- nav:top:end -->

> **Örnek uygulama:** [`lesson10`](apps/lesson10/) *(Weather API ve Weather MCP Server)*, [`log-mcp-lab`](apps/log-mcp-lab/) *(Loki log analizi MCP sunucusu)*

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- Tasarım dokümanlarından yola çıkarak bir REST API ve onu kullanan bir MCP sunucusunu yapay zeka ajanıyla **geliştirebilmeli**,
- **Streamable HTTP** ile çalışan bir MCP sunucusunu VS Code'a `mcp.json` üzerinden **tanıtabilmeli**,
- Ajanın bir soruyu cevaplarken hangi araçları ve hangi parametreleri kullandığını **izleyebilmeli**,
- Ajanın MCP üzerinden ürettiği cevapların doğruluğunu kaynak veriyle karşılaştırarak **doğrulayabilmeliyiz**.

**Ön koşullar:** [Bölüm 12](chapter-12.md#top) *(MCP kavramı ve transport mekanizmaları)*. Uygulama için `Node.js`, Python 3.10 veya üstü, VS Code ile GitHub Copilot ya da başka bir MCP istemcisi. `log-mcp-lab` için ayrıca Docker.

![day 10_00](./images/day_10_00.png)

[Nodejs tabanlı API Servisi](apps/lesson10/WeatherApi/WeatherStatisticApiDesign.md) ve bunu oluşturmak için kullanılan prompt *(Plan modu. Attachment olarak tasarım dokümanı eklenmiştir)*

```text
Create a nodejs based rest api service by using this design document.
```

[Python tabanlı MCP Server Projesi](apps/lesson10/WeatherMCPServer/WeatherMCPServerDesign.md) ve oluşturmak için kullanılan prompt *(Plan modu. Attachment olarak tasarım dokümanı eklenmiştir)*

```text
Create an MCP Server application by using Python. Use HTTP Streaming protocol. Discover required tools according to backend API service.
```

Örnek senaryoyu işletmek için öncelikle **WeatherApi** projesini çalıştırmak gerekir. Bu proje, hava durumuyla ilgili istatistikleri sağlayan bir REST API hizmetidir. **Nodejs** ile yazılmış program kodu aşağıdaki gibi çalıştırılabilir.

```bash
npm run dev
```

Bu servisi kullanan **MCP Server** ise **python** ile yazılmış olup **FastMCP** kütüphanesini kullanır. **Stremable HTTP** protokolüne göre çalışan MCP Server'ı terminalden aşağıdaki komutlarla çalıştırabiliriz.

```bash
python .\main.py
```

![day 10_01](./images/day_10_01.png)

Çalışan MCP server ile VS Code arabirimi üzerinden konuşabilmek için **mcp.json** dosyasına aşağıdaki bildirimi yapmamız gerekir.

```json
{
 "servers": {
  "Weather MCP Server": {
   "url": "http://localhost:8010/mcp",
   "type": "http"
  }
 }
}
```

Sonrasında herhangi bir ajanı kullanarak bu MCP sunucusunu keşfedebilir ve kullanabiliriz.

![day 10_02](./images/day_10_02.png)

> Bir başka MCP server örneği de [Log Loki MCP Server](apps/log-mcp-lab/docs/mcp-server.md) olabilir. İlgili klasörde örnek uygulama, setup düzeneği ve çıktılara da yer verilmektedir.

## Bu Bölümden Çıkarılacak Dersler

- Önce tasarım dokümanını yazmak, hem API'nin hem de MCP sunucusunun ajana daha tutarlı şekilde yazdırılmasını sağlar.
- MCP sunucusu, kullandığı API servisinin yeteneklerini aşamaz. API'nin cevaplayamadığı bir soruyu ajan da doğru cevaplayamaz, ancak bunu söylemek yerine tahmin yürütebilir.
- Ajanın hangi aracı hangi parametrelerle çağırdığını izlemek, cevabın neye dayandığını anlamanın en kısa yoludur.
- MCP sunucularından gelen analizler de bir yapay zeka çıktısıdır. Kritik sonuçlar kaynak veri üzerinden doğrulanmalıdır.

## Alıştırmalar

**Alıştırma 1 - Araç çağrılarını izlemek:** WeatherApi ve Weather MCP Server'ı çalıştırıp ajana üç farklı soru sorun. Her soru için hangi aracın hangi parametrelerle çağrıldığını not edin. Ardından API'nin veri sağlamadığı bir soru sorun *(örneğin gelecek haftanın hava tahmini)*. Ajan veri olmadığını mı söylüyor, yoksa bir tahmin mi üretiyor kontrol edin.

**Alıştırma 2 - Tasarımdan araca:** [`WeatherStatisticApiDesign.md`](apps/lesson10/WeatherApi/WeatherStatisticApiDesign.md) dokümanına yeni bir endpoint ekleyin ve ajana önce API'yi, sonra MCP sunucusunu güncellettirin. MCP sunucusundaki `discover_weather_api_tools` aracı yeni endpoint'i kendiliğinden fark etti mi, yoksa kodda bir değişiklik gerekti mi?

**Alıştırma 3 - Log analizini doğrulamak:** [`log-mcp-lab`](apps/log-mcp-lab/) klasöründeki kurulum adımlarını takip edin ve ajandan loglardaki anomalileri bulmasını isteyin. Ajanın tespit ettiği en az bir bulguyu Grafana üzerinden LogQL sorgusuyla kendiniz doğrulamaya çalışın. Ajanın atladığı ya da abarttığı bir bulgu var mı değerlendirin.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 12: MCP (Model Context Protocol) Kavramı ve MCP Server Yazılması](chapter-12.md#top) | [İçindekiler](README.md#top) | [Bölüm 14: Custom Agent, Skill ve Plugin Yapıları ile Çalışmak](chapter-14.md#top) |
<!-- nav:bottom:end -->
