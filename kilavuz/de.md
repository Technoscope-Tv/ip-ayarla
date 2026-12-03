# Technoscope IP Setup · Handbuch {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Hauptfenster](https://technoscopetv.com/assets/img/ip-acik.webp)

## Wozu dient das Programm? {#ne}

Das Programm gibt Ihrer Windows-Netzwerkkarte per Klick eine **statische IP**, eine **169.254**-Adresse für Dante oder **automatische IP (DHCP)**. Keine Kommandozeile, kein Suchen in den Netzwerkverbindungen. Es scannt das Netz nach einer freien Adresse und merkt sich häufig genutzte Einstellungen.

Keine Installation nötig. Zum Ändern von Adressen sind Administratorrechte nötig.

## Schnellstart {#hizli}

1. Zip herunterladen, entpacken und die exe doppelklicken. Die Frage nach Administratorrechten mit **Ja** beantworten.
2. Unter **1. Netzwerkkarte** die Karte wählen. Darunter steht ihre aktuelle Adresse.
3. Unter **2. Was möchten Sie tun?** statische IP, Dante 169.254 oder automatische IP wählen.
4. Für eine statische IP die Adresse eingeben oder **Freie IP finden** klicken.
5. **Übernehmen** klicken.

> Meldet Windows „Unbekannter Herausgeber“: **Weitere Informationen → Trotzdem ausführen**.

## Netzwerkkarte {#kart}

- Die Liste zeigt die Karten und ob sie verbunden sind. **Aktualisieren** erneuert die Liste.
- Aktuelle Adresse, Maske und DHCP-Status der Karte stehen darunter. „Automatisch, kein DHCP gefunden (APIPA)“ bedeutet: Die Karte steht auf DHCP, aber im Netz gibt es keinen DHCP-Server.
- **IP-Feld füllen mit:** legt fest, was beim Wählen einer Karte ins IP-Feld kommt: die aktuelle Adresse der Karte oder die erste freie Adresse (Scan).

## Was möchten Sie tun? {#mod}

- **Statische IP setzen (Adresse selbst eingeben):** IP-Adresse, Subnetzmaske und optional Gateway eintragen.
- **Statische 169.254-IP für Dante (Dante-Netze ohne DHCP):** Die Maske wird `255.255.0.0`, das Gateway bleibt leer. Die Adresse muss zwischen `169.254.1.1` und `169.254.254.254` liegen. So ist der PC in einem Dante-Netz ohne DHCP im selben Block wie die Dante-Geräte.
- **Zurück zu automatischer IP (DHCP):** Die Karte bezieht ihre Adresse wieder per DHCP.

## Freie Adresse finden {#bos}

- **Frei?** Prüft, ob ein anderes Gerät die eingegebene Adresse schon nutzt.
- **Freie IP finden:** Scannt das Netz der Karte (dauert 10–20 Sekunden) und trägt die erste unbenutzte Adresse ins IP-Feld ein. **■ Stopp** bricht ab; wird während der Namensabfrage gestoppt, ist die Liste ohne Namen fertig.
- **Liste öffnen…:** Das vollständige Ergebnis des letzten Scans: welche Adressen belegt oder frei sind, mit Gerätename, Hersteller (Audinate, Yamaha, Shure…) und MAC. **Nur freie Adressen zeigen** filtert. Freie Adresse doppelklicken oder auswählen und **Adresse verwenden** klicken. **Excel-Export** speichert eine farbige, filterbare `.xlsx`.

Ist die Adresse beim **Übernehmen** von einem anderen Gerät belegt, warnt das Programm und schlägt eine freie vor; dieselbe Adresse doppelt zu vergeben führt zu Konflikten.

## Zusätzliche IP-Adressen {#ekip}

Dieselbe Karte kann eine zweite Adresse erhalten, z. B. Dante 169.254 und Steuernetz zusammen. Mit **IP hinzufügen…** Adresse und Maske eintragen, mit **Entfernen** löschen. Dafür muss die Hauptadresse der Karte statisch sein.

## Favoriten {#favori}

**★ Speichern** legt die aktuelle Einstellung unter einem Namen ab (z. B. „Studio A Dante“). Außerdem merkt sich das Programm die letzten 3 Einstellungen. Ein Eintrag aus der Liste füllt das Formular; mit **Übernehmen** wird er gesetzt. **Löschen** entfernt den gewählten Eintrag.


## Aktualisierung {#guncelleme}

Beim Start prüft das Programm einmal im Internet, ob es eine neue Version gibt. Ohne Internet wird nichts angezeigt.

- Gibt es eine neue Version, erscheint im Kopfbereich statt "by Kamil Özgen · Technoscope" ein gelber Link: **Neue Version vX.Y verfügbar · Aktualisieren**.
- Nach einem Klick fragt das Programm nach. Mit **Ja** lädt es die neue Version in denselben Ordner, startet sie und löscht die alte exe.
- Das Programm installiert nie etwas von selbst. Ohne Klick ändert sich nichts.
- Ihre Einstellungen bleiben erhalten.
- Liegt das Programm in einem Ordner ohne Schreibrecht, öffnet sich die Release-Seite im Browser; dort die neue Zip-Datei laden.
- Zeigt eine Desktop-Verknüpfung auf die alte exe, die Verknüpfung für die neue exe neu anlegen (der Dateiname enthält die Version).
## Fehlerbehebung {#sorunlar}

**„Adresse konnte nicht gesetzt werden“**
Programm als Administrator starten. Sicherstellen, dass die Karte nicht von einem anderen Programm (VPN, Virtualisierung) verwaltet wird.

**„Die Karte hat keine Adresse. Ist das Kabel eingesteckt?“**
Kabel nicht eingesteckt oder Gegenstelle aus. Für die Suche nach einer freien Adresse muss die Karte mit einem Netz verbunden sein.

**Keine freie Adresse gefunden**
Der gescannte Block ist voll oder die Geräte antworten nicht. Eine andere Adresse eingeben und mit **Frei?** prüfen.

**Dante-Geräte sind nicht sichtbar**
In einem Dante-Netz ohne DHCP haben die Geräte 169.254-Adressen; den Modus **Dante 169.254** nutzen. Gibt es DHCP, zurück zu **automatischer IP**. Braucht das Netz dauerhaft DHCP, hilft der [DHCP-Server](https://github.com/Technoscope-Tv/dhcp-server).

## Einstellungen {#ayarlar}

Sprache, Design, Favoriten und letzte Einstellungen werden in `%AppData%\Technoscope\IPAyarla.txt` gespeichert.

## Kontakt {#iletisim}

Fragen und Vorschläge: der Link **Kontakt** im Programm oder info@technoscopetv.com. Neue Versionen: [github.com/Technoscope-Tv/ip-setup](https://github.com/Technoscope-Tv/ip-setup). Videos: [YouTube @Technoscope_Tv](https://www.youtube.com/@Technoscope_Tv).
