# Technoscope IP Ayarla

**Dante ve ses ağları için hızlı IP aracı** · *Quick IP tool for Dante and audio networks* · *Schnelles IP-Tool für Dante- und Audionetze*

by **Kamil Özgen · Technoscope**

🇹🇷 [Türkçe](#türkçe) · 🇬🇧 [English](#english) · 🇩🇪 [Deutsch](#deutsch)

---

## Türkçe

Windows'ta ağ kartınıza tek tıkla statik IP, Dante için 169.254 adresi ya da otomatik IP (DHCP) verin. Komut satırı ya da Ağ Bağlantıları menüleriyle uğraşmanız gerekmez.

### Özellikler
- **Statik IP, Dante 169.254 ya da DHCP**: tek tıkla
- **Boş adres bulma**: ağı tarar, kullanılmayan ilk adresi önerir
- **"Müsait mi?"**: yazdığınız adresi başka bir cihaz kullanıyor mu, kontrol eder
- **Tarama listesi**: hangi adres dolu, hangisi boş; cihaz adı ve üreticisiyle (Audinate, Yamaha, Shure…)
- **Excel'e aktarma**: renkli ve filtreli .xlsx dosyası
- **Ek IP**: aynı karta ikinci bir adres (örneğin Dante 169.254 + kontrol ağı)
- **Sık kullanılanlar**: ayarları kaydeder, son 3 ayarı hatırlar
- **Kullanım kılavuzu:** programda **?** ya da **F1** (internetsiz) · [Türkçe](kilavuz/tr.md) · [English](kilavuz/en.md) · [Deutsch](kilavuz/de.md)
- **Türkçe, English, Deutsch** · koyu / açık tema

### İndirme ve kullanım
1. [**Releases**](https://github.com/Technoscope-Tv/ip-ayarla/releases/latest) sayfasından son sürümün zip dosyasını indirin.
2. Zip'i açın, içindeki exe'ye (örneğin `Technoscope_IP_Ayarla_v1.18.exe`) çift tıklayın.
3. Adres değiştirebilmek için yönetici izni ister; açılan pencerede **Evet**'e tıklayın.

Kurulum gerekmez. Windows 10 ve 11'de ek bir şey yüklemeden çalışır (.NET Framework 4.8 Windows'ta hazır gelir).

> **Not:** Program imzasız olduğu için Windows "bilinmeyen yayıncı" uyarısı verebilir. **Ek bilgi → Yine de çalıştır** ile açabilirsiniz. Kaynak kodu zip'in içinde açıktır.

---

## English

Give your Windows network card a static IP, a 169.254 address for Dante or automatic IP (DHCP) with one click. No command line, no digging through Network Connections.

### Features
- **Static IP, Dante 169.254 or DHCP**: one click
- **Find a free address**: scans the network and suggests the first unused address
- **"Free?"**: checks whether another device already uses the address you typed
- **Scan list**: which addresses are used or free, with device name and manufacturer (Audinate, Yamaha, Shure…)
- **Export to Excel**: coloured, filterable .xlsx file
- **Extra IP**: a second address on the same card (e.g. Dante 169.254 + control network)
- **Favourites**: saves settings and remembers the last 3
- **User manual:** **?** or **F1** in the program (offline) · [English](kilavuz/en.md)
- **Türkçe, English, Deutsch** · dark / light theme

### Download and use
1. Download the zip of the latest version from [**Releases**](https://github.com/Technoscope-Tv/ip-ayarla/releases/latest).
2. Unzip it and double-click the exe inside (e.g. `Technoscope_IP_Ayarla_v1.18.exe`).
3. It asks for administrator rights to change addresses; click **Yes**.

No installation needed. Runs on Windows 10 and 11 out of the box (.NET Framework 4.8 is built in).

> **Note:** The program is not code-signed, so Windows may show an "unknown publisher" warning. Click **More info → Run anyway**. The source code is included in the zip.

---

## Deutsch

Geben Sie Ihrer Netzwerkkarte unter Windows mit einem Klick eine statische IP, eine 169.254-Adresse für Dante oder automatische IP (DHCP). Ohne Kommandozeile und ohne Netzwerkverbindungen-Menüs.

### Funktionen
- **Statische IP, Dante 169.254 oder DHCP**: mit einem Klick
- **Freie Adresse suchen**: scannt das Netz und schlägt die erste freie Adresse vor
- **„Frei?“**: prüft, ob ein anderes Gerät die eingegebene Adresse schon nutzt
- **Scan-Liste**: welche Adressen belegt oder frei sind, mit Gerätename und Hersteller (Audinate, Yamaha, Shure…)
- **Excel-Export**: farbige, filterbare .xlsx-Datei
- **Zusätzliche IP**: zweite Adresse auf derselben Karte (z. B. Dante 169.254 + Steuernetz)
- **Favoriten**: speichert Einstellungen und merkt sich die letzten 3
- **Handbuch:** **?** oder **F1** im Programm (offline) · [Deutsch](kilavuz/de.md)
- **Türkçe, English, Deutsch** · dunkles / helles Design

### Download und Nutzung
1. Zip der neuesten Version unter [**Releases**](https://github.com/Technoscope-Tv/ip-ayarla/releases/latest) herunterladen.
2. Entpacken und die exe darin doppelklicken (z. B. `Technoscope_IP_Ayarla_v1.18.exe`).
3. Für Adressänderungen sind Administratorrechte nötig; auf **Ja** klicken.

Keine Installation nötig. Läuft unter Windows 10 und 11 ohne Zusatzsoftware (.NET Framework 4.8 ist enthalten).

> **Hinweis:** Das Programm ist nicht signiert, daher kann Windows „Unbekannter Herausgeber“ anzeigen. **Weitere Informationen → Trotzdem ausführen** wählen. Der Quellcode liegt im Zip.

---

### Kaynak kodu / Source / Quellcode
Zip içinde (`…_kaynak.cs`) — C# WinForms, .NET Framework 4.x.

Üretici listesi: IEEE OUI kaydı, [Wireshark](https://www.wireshark.org/)'ın derlediği `manuf` dosyası üzerinden. · *Manufacturer list: IEEE OUI registry, via Wireshark's `manuf` file.* · *Herstellerliste: IEEE-OUI-Register, über die `manuf`-Datei von Wireshark.*

© 2026 Kamil Özgen · Technoscope — [MIT License](LICENSE)
