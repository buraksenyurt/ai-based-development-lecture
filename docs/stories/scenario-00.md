# Senaryo 00 - Marketplace ile Ortak Plugin Kullanımı

AzonWorks firmasının geliştirdiği bayi yönetim sistemi *(Dealer Management System)*, legacy bir .net projesi. Kod tabanı oldukça büyük. Beş ana modülün birleşiminden oluşan tek bir monolit sistem olarak çalışıyor. SQL Server veritabanını kullanıyor ve tek birim olarak dağıtılıyor *(Single Deployment Unit)*. Alınan yeni karar doğrultusunda bu ürüne paralel yeni bir versiyonu sıfırdan yazılmaya başlanıyor. Yeni sürüm agentic enstrümanlar da kullanılarak daha farklı bir mimari üzerine kurgulanıyor. Buna göre beş modül bağımsız birer modül olarak çalışacaklar. Her modül kendi kod tabanına, kendi veritabanına ve kendi dağıtım stratejisine sahip olacak. Ancak mimari bütünlük açısından aynı framework'ü, nuget paketlerini, mimari kararları ve kodlama standartlarını benimseyecekler. Senaryonun fark yaratan kısmı ise custom agent, skill gibi agentic bileşenlerin modüller arasında ortak kullanılabilmesi.

## İlk Yaklaşım

İlk senaryoyu aşağıdaki görselle özetleyebiliriz.

![scenario 00 01](scenario_00_01.png)

Her domain'de o domain için kullanılan agent, skill dosyaları ile mimari ve kodlama standartlarına ait dökümanlar yer alıyor. Aslında tüm agent ve skill içerikleri sadece domain adı farklı olarak tekrar ediliyor. Bu durum, modüller arasında ortak kullanılabilecek agent ve skill bileşenlerinin yönetimini zorlaştırıyor ve kod tekrarına yol açıyor. Bir süre sonra modüllerdeki agent spesifikasyonları birbirinden farklılaşmaya başlıyor. Aynı hizaya getirmenin zorlaşması, bakım maliyetlerini artırıyor ve geliştirme sürecini yavaşlatıyor. Bunun bir çok sebebi var. Kimi zaman agent'ın beklendiği gibi davranmaması ya da eksik bir skill, güncellenmemiş mimari karar belgesi *(architecture decision record)* gibi durumlar da bu süreci tetikliyor.

## İkinci Yaklaşım *(`.github-private` kullanımı)*

Bir sonraki versiyonda organizasyon bazında `.github-private` reposu ile ajanların ortaklaştırılması ve genel standartlara ait belgelerin de ayrı bir repo'dan refarans edilmesine karar veriliyor. Genel taslak aşağıda görüldüğü gibi.

![scenario 00 02](scenario_00_02.png)

`.github-private` organizasyon seviyesinde kullanılabilen özel bir repo. Bu repodaki agent'lar organizasyon dahilindeki tüm repolar tarafından kullanılabiliyor. Dolayısıyla modüller artık aynı personaya sahip agent'ları kullanıyorlar. Ayrıca mimari karar belgeleri, kodlama standartları, görsel tasarım dokümanları gibi genel içerikler de ayrı bir repo'dan referans ediliyor. Bu sayede modüller arasında ortak kullanılan bileşenlerin yönetimi kolaylaşıyor ve kod tekrarının önüne geçiliyor. Tabii bu teknikteki dezavantajlardan birisi context penceresine eklenecek içerikleri repolardan indirilmesi gerekliliği. Bu genel olarak her yeni oturumda yapılması gereken bir adım oluyor. Ayrıca tekniğin kullanıldığı tarih itibariyle skill belgeleri `.github-private` reposundan ortaklaşa açılamıyor. Bu sebeplerden üçüncü bir çözüme gidiliyor.

## Üçüncü Yaklaşım *(Marketplace kullanımı)*

Organizasyon seviyesinde açışan bir repo marketplace olarak tasarlanıp plugin mantığına geçiliyor. Aşağıdaki görsel bu yaklaşımı özetliyor.

![scenario 00 03](scenario_00_03.png)

Burada mantık oldukça basit. Marketplace aslında agent, skill ve resource'ların ayrı ayrı plug-in halinde paketlenebildiği bir pazar yeri ortamı sağlıyor. Klasör yapısı ve içeriği Github'a özel olarak tasarlanmış durumda. Modüller kendi agentik ortamlarına ilgili `plug-in` leri dahil edip kullanıyorlar.
