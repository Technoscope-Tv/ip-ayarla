# Technoscope IP Setup · User manual {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Main window](https://technoscopetv.com/assets/img/ip-acik.webp)

## What does it do? {#ne}

This program gives your Windows network card a **static IP**, a **169.254** address for Dante or **automatic IP (DHCP)** with one click. No command line, no digging through Network Connections. It scans the network to find a free address and remembers the settings you use often.

No installation needed. It asks for administrator rights to change addresses.

## Quick start {#hizli}

1. Download and unzip, then double-click the exe. Click **Yes** when asked for administrator rights.
2. Choose the card in **1. Network card**. Its current address is shown below.
3. In **2. What do you want to do?** choose static IP, Dante 169.254 or automatic IP.
4. For a static IP, type the address or click **Find free IP**.
5. Click **Apply**.

> If Windows shows "unknown publisher": **More info → Run anyway**.

## Network card {#kart}

- The list shows the cards and whether they are connected. **Refresh** updates the list.
- The card's current address, mask and DHCP state are shown below it. "Automatic, no DHCP found (APIPA)" means the card is set to DHCP but there is no DHCP server on the network.
- **Fill the IP box with:** decides what goes into the IP box when you choose a card: the card's current address or the first free address (scans the network).

## What do you want to do? {#mod}

- **Set static IP (I'll type the address):** You enter the IP address, subnet mask and an optional gateway.
- **Static 169.254 IP for Dante (Dante networks without DHCP):** The mask becomes `255.255.0.0`, the gateway stays empty. The address must be between `169.254.1.1` and `169.254.254.254`. This puts the PC in the same block as the Dante devices on a Dante network without DHCP.
- **Back to automatic IP (DHCP):** The card gets its address from DHCP again.

## Finding a free address {#bos}

- **Free?** Checks whether another device already uses the address you typed.
- **Find free IP:** Scans the card's network (can take 10–20 seconds) and puts the first unused address into the IP box. **■ Stop** interrupts it; if you stop while device names are being looked up, the list is ready without names.
- **Open list…:** The full result of the last scan: which addresses are used or free, with device name, manufacturer (Audinate, Yamaha, Shure…) and MAC. **Show free addresses only** filters it. Double-click a free address or select it and click **Use this address**. **Export to Excel** saves a coloured, filterable `.xlsx`.

When you click **Apply** and the address is used by another device, the program warns you and suggests a free one; giving the same address causes a conflict.

## Extra IP addresses {#ekip}

You can give the same card a second address, e.g. Dante 169.254 and the control network together. Use **Add extra IP…** to enter the address and mask, **Remove** to delete it. For an extra IP the card's main address must be static.

## Favourites {#favori}

**★ Save** stores the current setting under a name (e.g. "Studio A Dante"). The program also remembers the last 3 settings. Choosing one from the list fills in the form; click **Apply** to set it. **Delete** removes the selected entry.


## Updates {#guncelleme}

When it starts, the program checks once on the internet whether a new version exists. Without internet it shows nothing.

- If there is a new version, a yellow link replaces "by Kamil Özgen · Technoscope" in the header: **New version vX.Y available · Update**.
- Click it and the program asks first. If you click **Yes**, it downloads the new version into the same folder, starts it and deletes the old exe.
- The program never installs anything by itself. Nothing changes until you click.
- Your settings are kept.
- If the program is in a folder it cannot write to, the release page opens in your browser; download the new zip there.
- If a desktop shortcut points to the old exe, create it again for the new exe (the file name contains the version).
## Troubleshooting {#sorunlar}

**"Could not set the address"**
Run the program as administrator. Make sure the card is not managed by another program (VPN, virtualisation software).

**"The card has no address. Is the cable plugged in?"**
The cable is not plugged in or the other side is off. The card must be connected to a network to find a free address.

**No free address found**
The scanned block is full or the devices don't answer. Type another address and check it with **Free?**.

**I can't see the Dante devices**
On a Dante network without DHCP the devices are on 169.254; use the **Dante 169.254** mode. If there is DHCP, go back to **automatic IP**. If the network needs DHCP all the time, use [DHCP Server](https://github.com/Technoscope-Tv/dhcp-server).

## Settings {#ayarlar}

Language, theme, favourites and recent settings are stored in `%AppData%\Technoscope\IPAyarla.txt`.

## Contact {#iletisim}

Questions and ideas: the **Contact** link in the program or info@technoscopetv.com. New versions: [github.com/Technoscope-Tv/ip-setup](https://github.com/Technoscope-Tv/ip-setup). Videos: [YouTube @Technoscope_Tv](https://www.youtube.com/@Technoscope_Tv).
