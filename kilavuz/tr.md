# Technoscope IP Setup · Kullanım kılavuzu {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Ana ekran](https://technoscopetv.com/assets/img/ip-acik.webp)

## Ne işe yarar? {#ne}

Bu program Windows'ta ağ kartınıza tek tıkla **statik IP**, Dante için **169.254** adresi ya da **otomatik IP (DHCP)** verir. Komut satırı ya da Ağ Bağlantıları menüleriyle uğraşmanız gerekmez. Ağı tarayıp boş adresi kendisi bulur, sık kullandığınız ayarları hatırlar.

Kurulum gerekmez. Adres değiştirmek için yönetici izni ister.

## Hızlı başlangıç {#hizli}

1. Zip'i indirin, açın, exe'ye çift tıklayın. Yönetici izni sorulursa **Evet** deyin.
2. **1. Ağ kartı** bölümünde kartı seçin. Altında kartın şu anki adresi görünür.
3. **2. Ne yapmak istiyorsunuz?** bölümünde birini seçin: statik IP, Dante 169.254 ya da otomatik IP.
4. Statik IP için adresi yazın ya da **Boş adres bul**'a basın.
5. **Uygula**'ya basın.

> Windows "bilinmeyen yayıncı" uyarısı verirse: **Ek bilgi → Yine de çalıştır**.

## Ağ kartı {#kart}

- Listede kartlar bağlı olup olmadıklarıyla görünür. **Yenile** listeyi tazeler.
- Kartın şu anki adresi, maskesi ve DHCP durumu kartın altında yazar. "Otomatik, DHCP bulunamadı (APIPA)" yazıyorsa kart DHCP'ye ayarlı ama ağda DHCP sunucusu yoktur.
- **IP kutusuna ne gelsin?** seçimi, kart seçilince IP kutusunu neyle dolduracağını belirler: kartın şu anki adresi ya da ilk boş adres (ağı tarar).

## Ne yapmak istiyorsunuz? {#mod}

- **Statik IP ver (adresi ben yazacağım):** IP adresi, subnet mask ve isteğe bağlı gateway yazarsınız.
- **Dante için 169.254 statik IP ver (DHCP olmayan Dante ağları):** Maske `255.255.0.0` olur, gateway boş kalır. Adres `169.254.1.1` – `169.254.254.254` arasında olmalı. DHCP'si olmayan bir Dante ağında bilgisayarın Dante cihazlarıyla aynı blokta olmasını sağlar.
- **Otomatik IP'ye dön (DHCP):** Kart adresini yeniden DHCP'den alır.

## Boş adres bulma {#bos}

- **Müsait mi?** Yazdığınız adresi başka bir cihaz kullanıyor mu, kontrol eder.
- **Boş adres bul:** Kartın ağını tarar (10–20 saniye sürebilir) ve kullanılmayan ilk adresi IP kutusuna yazar. **■ Durdur** ile kesebilirsiniz; cihaz adları sorgulanırken durdurursanız liste adsız da hazırdır.
- **Listeyi aç…:** Son taramanın tam listesi: hangi adres dolu, hangisi boş; cihaz adı, üretici (Audinate, Yamaha, Shure…) ve MAC. **Sadece boş adresleri göster** ile süzülür. Boş bir adrese çift tıklayın ya da seçip **Bu adresi kullan**'a basın. **Excel'e aktar** renkli, filtreli bir `.xlsx` kaydeder.

**Uygula**'ya bastığınızda adres başka bir cihazdaysa program uyarır ve boş bir adres önerir; aynı adresi vermek çakışmaya yol açar.

## Ek IP adresleri {#ekip}

Aynı karta ikinci bir adres verebilirsiniz; ör. Dante 169.254 ile kontrol ağı birlikte. **Ek IP ekle…** ile adres ve maske yazın, **Kaldır** ile silin. Ek IP için kartın ana adresi statik olmalıdır.

## Sık kullanılanlar {#favori}

**★ Kaydet** o anki ayara bir isim vererek saklar (ör. "Stüdyo A Dante"). Program ayrıca son 3 ayarı hatırlar. Listeden seçince ayar forma gelir; **Uygula** ile verirsiniz. **Sil** seçili kaydı siler.


## Güncelleme {#guncelleme}

Program açılışta internetten yeni sürüm olup olmadığına bir kez bakar. İnternet yoksa hiçbir şey göstermez.

- Yeni sürüm varsa başlıkta "by Kamil Özgen · Technoscope" yazısının yerinde sarı bir bağlantı çıkar: **Yeni sürüm vX.Y hazır · Güncelle**.
- Bağlantıya basınca program onay ister. **Evet** derseniz yeni sürümü indirir, aynı klasöre koyar, yeni sürümü açar ve eski exe'yi siler.
- Program kendiliğinden hiçbir şey kurmaz. Siz basmadıkça bir şey değişmez.
- Ayarlarınız korunur.
- Program yazılamayan bir klasördeyse sürüm sayfası tarayıcıda açılır; yeni zip'i oradan indirin.
- Masaüstü kısayolu eski exe'yi gösteriyorsa yeni exe için kısayolu yeniden oluşturun (dosya adında sürüm numarası var).
## Sorun giderme {#sorunlar}

**"Adres verilemedi"**
Programı yönetici olarak çalıştırın. Kartın başka bir program (VPN, sanallaştırma yazılımı) tarafından yönetilmediğinden emin olun.

**"Kartın şu an bir adresi yok. Kablo takılı mı?"**
Kablo takılı değil ya da karşı taraf kapalı. Boş adres bulmak için kartın bir ağa bağlı olması gerekir.

**Boş adres bulunamadı**
Taranan bloğun tamamı dolu ya da cihazlar cevap vermiyor. Başka bir adres yazıp **Müsait mi?** ile kontrol edin.

**Dante cihazlarını göremiyorum**
Dante ağında DHCP yoksa cihazlar 169.254 adresindedir; **Dante için 169.254** modunu kullanın. DHCP varsa **Otomatik IP**'ye dönün. Ağda sürekli DHCP lazımsa [DHCP Server](https://github.com/Technoscope-Tv/dhcp-server) kullanılabilir.

## Ayarlar {#ayarlar}

Dil, tema, sık kullanılanlar ve son ayarlar `%AppData%\Technoscope\IPAyarla.txt` dosyasında saklanır.

## İletişim {#iletisim}

Soru ve öneriler için programdaki **İletişim** bağlantısı ya da info@technoscopetv.com. Yeni sürümler: [github.com/Technoscope-Tv/ip-setup](https://github.com/Technoscope-Tv/ip-setup). Videolar: [YouTube @Technoscope_Tv](https://www.youtube.com/@Technoscope_Tv).
