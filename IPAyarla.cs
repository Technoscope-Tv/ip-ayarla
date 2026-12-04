// Technoscope IP Setup - Dante ve ses ağları için hızlı IP aracı
// .NET Framework 4.x / Windows Forms
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: AssemblyTitle("Technoscope IP Setup")]
[assembly: AssemblyProduct("Technoscope IP Setup")]
[assembly: AssemblyCompany("Kamil Özgen · Technoscope")]
[assembly: AssemblyCopyright("© 2026 Kamil Özgen · Technoscope")]
[assembly: AssemblyDescription("Dante ve ses ağları için hızlı IP aracı")]
[assembly: AssemblyVersion("1.21.0.0")]
[assembly: AssemblyFileVersion("1.21.0.0")]

namespace Technoscope
{
    // Dil: 0 = Türkçe, 1 = English, 2 = Deutsch
    static class Dil
    {
        public static int K;
        public static readonly string[] Kodlar = { "tr", "en", "de" };
        public static readonly string[] Adlar = { "Türkçe", "English", "Deutsch" };
        public static string T(string tr, string en, string de) { return K == 1 ? en : K == 2 ? de : tr; }
        public static System.Globalization.CultureInfo Kultur { get { return new System.Globalization.CultureInfo(K == 1 ? "en-US" : K == 2 ? "de-DE" : "tr-TR"); } }

        // Kayıtlı dil; yoksa Windows'un dili
        public static void Yukle(string dosya)
        {
            string w = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            K = w == "tr" ? 0 : w == "de" ? 2 : 1;
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|dil|")) { int i = Array.IndexOf(Kodlar, s.Substring(9)); if (i >= 0) K = i; }
            }
            catch { }
        }
    }

    // Koyu / açık tema. İlk açılışta Windows'un temasına uyar, sonra seçim hatırlanır.
    static class Tema
    {
        public static bool Koyu;

        public static Color Zemin { get { return Koyu ? Color.FromArgb(28, 30, 34) : Color.FromArgb(244, 247, 251); } }
        public static Color Yuzey { get { return Koyu ? Color.FromArgb(38, 41, 46) : Color.White; } }
        public static Color Giris { get { return Koyu ? Color.FromArgb(22, 24, 28) : Color.White; } }
        public static Color Dugme { get { return Koyu ? Color.FromArgb(54, 58, 66) : SystemColors.Control; } }
        public static Color Kenar { get { return Koyu ? Color.FromArgb(78, 84, 94) : Color.FromArgb(200, 205, 212); } }
        public static Color Metin { get { return Koyu ? Color.FromArgb(228, 232, 238) : Color.FromArgb(40, 50, 65); } }
        public static Color Ikincil { get { return Koyu ? Color.FromArgb(160, 170, 185) : Color.FromArgb(60, 70, 85); } }
        public static Color Yesil { get { return Koyu ? Color.FromArgb(95, 210, 135) : Color.FromArgb(20, 130, 70); } }
        public static Color Kirmizi { get { return Koyu ? Color.FromArgb(255, 120, 120) : Color.FromArgb(200, 40, 40); } }
        public static Color SatirDolu { get { return Koyu ? Color.FromArgb(82, 40, 42) : Color.FromArgb(253, 228, 225); } }
        public static Color SatirBos { get { return Koyu ? Color.FromArgb(30, 66, 46) : Color.FromArgb(226, 245, 233); } }
        public static readonly Color Mavi = Color.FromArgb(30, 144, 255);
        public static readonly Color Baslik = Color.FromArgb(8, 16, 32);

        // Kayıtlı tema; yoksa Windows'un "uygulama modu"
        public static void Yukle(string dosya)
        {
            Koyu = false;
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    if (v is int) Koyu = (int)v == 0;
                }
            }
            catch { }
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|tema|")) Koyu = s.Substring(10) == "koyu";
            }
            catch { }
        }

        public static string AyarSatiri() { return "AYAR|tema|" + (Koyu ? "koyu" : "acik"); }

        // Başlıktaki ☾ / ☀ düğmesi
        public static Button Dugmesi(Point konum, Action degisti)
        {
            var b = new Button
            {
                Text = Koyu ? "☀" : "☾", Location = konum, Size = new Size(30, 24), Tag = "sabit",
                FlatStyle = FlatStyle.Flat, BackColor = Baslik, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Symbol", 10f), TabStop = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(b, Koyu ? Dil.T("Açık tema", "Light theme", "Helles Design") : Dil.T("Koyu tema", "Dark theme", "Dunkles Design"));
            b.Click += (o, e) => { Koyu = !Koyu; degisti(); };
            return b;
        }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);

        static void TutamactaCalistir(Control c, Action<Control> is_)
        {
            if (c.IsHandleCreated) { try { is_(c); } catch { } }
            else c.HandleCreated += (o, e) => { try { is_(c); } catch { } };
        }

        // Pencereyi ve içindeki her şeyi seçili temaya boya
        public static void Uygula(Form f)
        {
            f.BackColor = Zemin; f.ForeColor = Metin;
            if (Koyu)
                TutamactaCalistir(f, c =>
                {
                    int v = 1;
                    if (DwmSetWindowAttribute(c.Handle, 20, ref v, 4) != 0) DwmSetWindowAttribute(c.Handle, 19, ref v, 4);
                });
            foreach (Control c in f.Controls) Boya(c);
        }

        static void KoyuKaydirma(Control c)
        {
            if (Koyu) TutamactaCalistir(c, k => SetWindowTheme(k.Handle, "DarkMode_Explorer", null));
        }

        static void Boya(Control c)
        {
            if ("baslik".Equals(c.Tag) || "sabit".Equals(c.Tag)) return;
            if (c is Button)
            {
                var b = (Button)c;
                if (Koyu) { b.FlatStyle = FlatStyle.Flat; b.BackColor = Dugme; b.ForeColor = Metin; b.FlatAppearance.BorderColor = Kenar; }
            }
            else if (c is TextBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
                KoyuKaydirma(c);
            }
            else if (c is ComboBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((ComboBox)c).FlatStyle = FlatStyle.Flat;
            }
            else if (c is ListBox) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((ListBox)c).BorderStyle = BorderStyle.FixedSingle; KoyuKaydirma(c); }
            else if (c is ListView) { c.BackColor = Giris; c.ForeColor = Metin; ListeBasligi((ListView)c); KoyuKaydirma(c); }
            else if (c is GroupBox) { c.ForeColor = Metin; if (Koyu) ((GroupBox)c).FlatStyle = FlatStyle.Flat; }
            else if (c is CheckBox || c is RadioButton) c.ForeColor = Metin;
            else if (c is LinkLabel) { }
            else if (c is Label) c.ForeColor = c.ForeColor.ToArgb() == Color.FromArgb(60, 70, 85).ToArgb() ? Ikincil : Metin;
            else if (c is UserControl || c is Panel) c.BackColor = Yuzey;
            foreach (Control k in c.Controls) Boya(k);
        }

        // Koyu temada liste başlıklarını da koyu çiz
        static void ListeBasligi(ListView lv)
        {
            if (!Koyu) return;
            lv.OwnerDraw = true;
            lv.DrawColumnHeader += (o, e) =>
            {
                using (var b = new SolidBrush(Dugme)) e.Graphics.FillRectangle(b, e.Bounds);
                using (var p = new Pen(Kenar)) e.Graphics.DrawLine(p, e.Bounds.Right - 1, e.Bounds.Top + 3, e.Bounds.Right - 1, e.Bounds.Bottom - 4);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, lv.Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), Metin,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            };
            lv.DrawItem += (o, e) => e.DrawDefault = true;
            lv.DrawSubItem += (o, e) => e.DrawDefault = true;
        }
    }

    // ================= Kılavuz (exe içine gömülü Markdown → HTML) =================
    static class Kilavuz
    {
        public static string Md(string kod)
        {
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("kilavuz-" + kod + ".md");
                if (s == null) return null;
                using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
            }
            catch { return null; }
        }

        static string Esc(string s) { return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;"); }

        static string Satir(string s)
        {
            s = Esc(s);
            s = Regex.Replace(s, @"`([^`]+)`", "<code>$1</code>");
            s = Regex.Replace(s, @"\*\*(.+?)\*\*", "<b>$1</b>");
            s = Regex.Replace(s, @"\[([^\]]+)\]\(([^)\s]+)\)", "<a href=\"$2\">$1</a>");
            return s;
        }

        // Kılavuzda kullanılan kadar Markdown: başlık {#id}, paragraf, liste, tablo, kod, alıntı. Resimler programda gösterilmez.
        public static string Html(string md)
        {
            var sb = new StringBuilder();
            var para = new List<string>(); string liste = null; List<string[]> tablo = null; bool kod = false;
            Action kapat = () =>
            {
                if (para.Count > 0) { sb.Append("<p>").Append(string.Join(" ", para)).Append("</p>\n"); para.Clear(); }
                if (liste != null) { sb.Append("</").Append(liste).Append(">\n"); liste = null; }
                if (tablo != null)
                {
                    sb.Append("<table>");
                    for (int i = 0; i < tablo.Count; i++)
                    {
                        sb.Append("<tr>");
                        foreach (var c in tablo[i]) sb.Append(i == 0 ? "<th>" : "<td>").Append(Satir(c)).Append(i == 0 ? "</th>" : "</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>\n"); tablo = null;
                }
            };
            foreach (var ham in (md ?? "").Replace("\r", "").Split('\n'))
            {
                if (kod) { if (ham.StartsWith("```")) { sb.Append("</pre>\n"); kod = false; } else sb.Append(Esc(ham)).Append("\n"); continue; }
                if (ham.StartsWith("```")) { kapat(); sb.Append("<pre>"); kod = true; continue; }
                string t = ham.Trim();
                if (t == "") { kapat(); continue; }
                var m = Regex.Match(t, @"^(#{1,3})\s+(.*?)(?:\s+\{#([\w-]+)\})?$");
                if (m.Success)
                {
                    kapat(); int n = m.Groups[1].Length;
                    sb.Append("<h").Append(n).Append(m.Groups[3].Success ? " id=\"" + m.Groups[3].Value + "\"" : "").Append(">").Append(Satir(m.Groups[2].Value)).Append("</h").Append(n).Append(">\n");
                    continue;
                }
                if (t.StartsWith("|"))
                {
                    if (tablo == null) { kapat(); tablo = new List<string[]>(); }
                    var h = t.Trim('|').Split('|').Select(x => x.Trim()).ToArray();
                    if (!h.All(x => Regex.IsMatch(x, @"^:?-+:?$"))) tablo.Add(h);
                    continue;
                }
                if (Regex.IsMatch(t, @"^!\[[^\]]*\]\([^)]+\)$")) { kapat(); continue; }
                m = Regex.Match(t, @"^([-*]|\d+\.)\s+(.*)$");
                if (m.Success)
                {
                    string tur = char.IsDigit(m.Groups[1].Value[0]) ? "ol" : "ul";
                    if (liste != tur) { kapat(); sb.Append("<").Append(tur).Append(">\n"); liste = tur; }
                    sb.Append("<li>").Append(Satir(m.Groups[2].Value)).Append("</li>\n");
                    continue;
                }
                if (t.StartsWith(">")) { kapat(); sb.Append("<blockquote>").Append(Satir(t.TrimStart('>').Trim())).Append("</blockquote>\n"); continue; }
                if (liste != null || tablo != null) kapat();
                para.Add(Satir(t));
            }
            kapat();
            if (kod) sb.Append("</pre>\n");
            return sb.ToString();
        }

        public static string Sayfa(string md, bool koyu)
        {
            string z = koyu ? "#1c1e22" : "#f4f7fb", y = koyu ? "#26292e" : "#ffffff", m = koyu ? "#e4e8ee" : "#283241", k = koyu ? "#4e545e" : "#c8cdd4", a = koyu ? "#9fd0ff" : "#1565c0", kz = koyu ? "#16181c" : "#eef2f7";
            return "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><style>" +
                "body{margin:0;background:" + z + ";color:" + m + ";font:15px/1.55 'Segoe UI',sans-serif}" +
                ".s{max-width:760px;margin:0 auto;padding:18px 26px 40px;background:" + y + ";min-height:100%}" +
                "h1{font:600 24px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:6px 0 4px;color:#1e90ff}" +
                "h2{font:600 19px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:28px 0 8px;padding-top:12px;border-top:1px solid " + k + "}" +
                "h3{font:600 16px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:18px 0 6px}" +
                "a{color:" + a + "}code{font:13px Consolas,monospace;background:" + kz + ";padding:1px 4px;border-radius:3px}" +
                "pre{font:13px/1.45 Consolas,monospace;background:" + kz + ";border:1px solid " + k + ";padding:10px 12px;overflow:auto}" +
                "table{border-collapse:collapse;width:100%;margin:8px 0}th,td{border:1px solid " + k + ";padding:6px 8px;text-align:left;vertical-align:top}th{background:" + kz + "}" +
                "blockquote{margin:12px 0;padding:8px 12px;border-left:4px solid #1e90ff;background:" + kz + "}li{margin:3px 0}" +
                "</style></head><body><div class=\"s\">" + Html(md) + "</div></body></html>";
        }
    }

    class KilavuzForm : Form
    {
        static KilavuzForm acik;
        readonly WebBrowser wb;
        string bekleyen;

        public static void Goster(string bolum)
        {
            if (acik == null || acik.IsDisposed) { acik = new KilavuzForm(); acik.Show(); }
            else { if (acik.WindowState == FormWindowState.Minimized) acik.WindowState = FormWindowState.Normal; acik.Activate(); }
            acik.Git(bolum);
        }

        KilavuzForm()
        {
            Text = Dil.T("Kılavuz", "Manual", "Handbuch") + " · " + "Technoscope IP Setup";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(860, Math.Min(820, Screen.PrimaryScreen.WorkingArea.Height - 40));
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            wb = new WebBrowser { Dock = DockStyle.Fill, IsWebBrowserContextMenuEnabled = false, AllowWebBrowserDrop = false, ScriptErrorsSuppressed = true };
            wb.Navigating += (o, e) =>
            {
                string u = e.Url.ToString();
                if (u.StartsWith("http") || u.StartsWith("mailto:")) { e.Cancel = true; MainForm.Ac(u); }
            };
            wb.DocumentCompleted += (o, e) => { if (bekleyen != null) { Kaydir(bekleyen); bekleyen = null; } };
            Controls.Add(wb);
            Tema.Uygula(this);
            string md = Kilavuz.Md(Dil.Kodlar[Dil.K]) ?? Kilavuz.Md("tr") ?? "# " + "Technoscope IP Setup";
            wb.DocumentText = Kilavuz.Sayfa(md, Tema.Koyu);
        }

        void Git(string b)
        {
            if (string.IsNullOrEmpty(b)) return;
            if (wb.ReadyState == WebBrowserReadyState.Complete && wb.Document != null) Kaydir(b); else bekleyen = b;
        }

        void Kaydir(string b) { try { var el = wb.Document.GetElementById(b); if (el != null) el.ScrollIntoView(true); } catch { } }
    }

    // ================= Güncelleme (soran) =================
    // Açılışta GitHub'daki son sürüme bir kez bakar. Yeni sürüm varsa başlıkta sarı bir bağlantı gösterir.
    // Asla kendiliğinden kurmaz: kullanıcı "Güncelle"ye basıp onaylarsa zip'i indirir, yeni exe'yi aynı klasöre koyar,
    // yeni programı açar ve eski exe'yi sildirir. Ayarlar (%APPDATA%) olduğu gibi kalır.
    static class Guncelleme
    {
        const string Repo = "Technoscope-Tv/ip-setup";
        static readonly object kilit = new object();
        static bool soruldu, indiriliyor;
        static string yeniSurum, zipAdres, sayfaAdres;
        static Action bulundu;

        static bool TestModu()
        {
            foreach (var a in Environment.GetCommandLineArgs()) if (a == "--selftest" || a == "--ekran") return true;
            return false;
        }

        // Yeni sürüm açılınca eskisini siler (eski program kapanana kadar birkaç saniye dener)
        public static void EskiyiSil()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--eskisini-sil");
            if (i < 0 || i + 1 >= args.Length) return;
            string eski = args[i + 1];
            if (string.Equals(Path.GetFullPath(eski), Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)) return;
            new Thread(() =>
            {
                for (int k = 0; k < 60; k++)
                {
                    try { if (!File.Exists(eski)) return; File.Delete(eski); return; }
                    catch { Thread.Sleep(500); }
                }
            }) { IsBackground = true }.Start();
        }

        // Başlıktaki "by Kamil Özgen · Technoscope" yazısının yerine bağlantıyı koyar
        public static void Bagla(Form f, Label by, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (TestModu() || by.Parent == null) return;
            var lnk = new LinkLabel
            {
                AutoSize = true, Location = by.Location, BackColor = by.BackColor, Font = new Font(by.Font, FontStyle.Bold),
                LinkColor = Color.FromArgb(255, 204, 51), ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Visible = false
            };
            by.Parent.Controls.Add(lnk);
            lnk.BringToFront();
            Action goster = () =>
            {
                if (lnk.IsDisposed || yeniSurum == null) return;
                lnk.Text = string.Format(Dil.T("Yeni sürüm v{0} hazır · Güncelle", "New version v{0} available · Update", "Neue Version v{0} verfügbar · Aktualisieren"), yeniSurum);
                lnk.Visible = true;
                by.Visible = false;
            };
            lnk.LinkClicked += (o, e) => Tikla(f, lnk, mesgul, baslik, mesgulYazi);
            if (yeniSurum != null) { goster(); return; }
            Action bul = () =>
            {
                try
                {
                    if (f.IsDisposed) return;
                    if (f.IsHandleCreated) f.BeginInvoke(goster);
                    else f.HandleCreated += (o, e) => f.BeginInvoke(goster);
                }
                catch { }
            };
            lock (kilit) bulundu += bul;
            f.FormClosed += (o, e) => { lock (kilit) bulundu -= bul; };
            if (soruldu) return;
            soruldu = true;
            new Thread(Sor) { IsBackground = true }.Start();
        }

        static HttpWebRequest Istek(string adres, int sure)
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            var r = (HttpWebRequest)WebRequest.Create(adres);
            r.UserAgent = "Technoscope-Tools";
            r.Timeout = sure;
            r.ReadWriteTimeout = sure;
            return r;
        }

        static void Sor()
        {
            try
            {
                var r = Istek("https://api.github.com/repos/" + Repo + "/releases/latest", 8000);
                r.Accept = "application/vnd.github+json";
                string j;
                using (var y = r.GetResponse())
                using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) j = s.ReadToEnd();
                var m = Regex.Match(j, "\"tag_name\"\\s*:\\s*\"v?(\\d+)\\.(\\d+)");
                if (!m.Success) return;
                int maj = int.Parse(m.Groups[1].Value), min = int.Parse(m.Groups[2].Value);
                var bu = Assembly.GetExecutingAssembly().GetName().Version;
                if (maj < bu.Major || (maj == bu.Major && min <= bu.Minor)) return;
                var z = Regex.Match(j, "\"browser_download_url\"\\s*:\\s*\"([^\"]+\\.zip)\"");
                var h = Regex.Match(j, "\"html_url\"\\s*:\\s*\"([^\"]+/releases/tag/[^\"]+)\"");
                zipAdres = z.Success ? z.Groups[1].Value : null;
                sayfaAdres = h.Success ? h.Groups[1].Value : "https://github.com/" + Repo + "/releases/latest";
                yeniSurum = maj + "." + min;
                Action a;
                lock (kilit) a = bulundu;
                if (a != null) a();
            }
            catch { } // İnternet yoksa sessizce geç
        }

        static void SayfayiAc()
        {
            try { Process.Start(new ProcessStartInfo(sayfaAdres ?? "https://github.com/" + Repo + "/releases/latest") { UseShellExecute = true }); } catch { }
        }

        static bool Yazilabilir(string klasor)
        {
            try
            {
                string t = Path.Combine(klasor, ".technoscope-yazma-testi");
                File.WriteAllText(t, "x");
                File.Delete(t);
                return true;
            }
            catch { return false; }
        }

        static void Tikla(Form f, LinkLabel lnk, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (indiriliyor) return;
            if (mesgul != null && mesgul()) { MessageBox.Show(f, mesgulYazi, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string exe = Application.ExecutablePath, klasor = Path.GetDirectoryName(exe);
            if (zipAdres == null || !Yazilabilir(klasor))
            {
                MessageBox.Show(f, Dil.T("Program bu klasöre yeni sürümü yazamıyor. Sürüm sayfası tarayıcıda açılacak; yeni zip dosyasını oradan indirin.",
                                         "The program cannot write the new version to this folder. The release page will open in your browser; download the new zip there.",
                                         "Das Programm kann die neue Version nicht in diesen Ordner schreiben. Die Release-Seite wird im Browser geöffnet; dort die neue Zip-Datei herunterladen."),
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                SayfayiAc();
                return;
            }
            if (MessageBox.Show(f, string.Format(Dil.T("{0} v{1} indirilip bu klasöre konsun mu?\n\nProgram kapanır, yeni sürüm açılır ve eski exe silinir. Ayarlarınız korunur.",
                                                       "Download {0} v{1} into this folder?\n\nThe program closes, the new version opens and the old exe is deleted. Your settings are kept.",
                                                       "{0} v{1} herunterladen und in diesen Ordner legen?\n\nDas Programm schließt sich, die neue Version startet und die alte exe wird gelöscht. Ihre Einstellungen bleiben erhalten."), baslik, yeniSurum),
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            indiriliyor = true;
            string eskiYazi = lnk.Text;
            lnk.Text = Dil.T("Yeni sürüm indiriliyor…", "Downloading new version…", "Neue Version wird geladen…");
            lnk.Enabled = false;
            new Thread(() =>
            {
                string yeniExe = null, hata = null;
                try
                {
                    var ms = new MemoryStream();
                    using (var y = Istek(zipAdres, 30000).GetResponse())
                    using (var s = y.GetResponseStream()) s.CopyTo(ms);
                    ms.Position = 0;
                    using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
                    {
                        var g = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
                        if (g == null) throw new Exception(Dil.T("Zip dosyasında program bulunamadı.", "No program found in the zip file.", "Kein Programm in der Zip-Datei gefunden."));
                        string hedef = Path.Combine(klasor, g.Name);
                        if (string.Equals(hedef, exe, StringComparison.OrdinalIgnoreCase))
                            hedef = Path.Combine(klasor, Path.GetFileNameWithoutExtension(g.Name) + "_yeni.exe");
                        string gecici = hedef + ".indiriliyor";
                        using (var es = g.Open())
                        using (var fs = File.Create(gecici)) es.CopyTo(fs);
                        if (File.Exists(hedef)) File.Delete(hedef);
                        File.Move(gecici, hedef);
                        yeniExe = hedef;
                    }
                }
                catch (Exception ex) { hata = ex.Message; }
                try { f.BeginInvoke((Action)(() => Bitti(f, lnk, eskiYazi, yeniExe, hata, exe, mesgul, baslik, mesgulYazi))); } catch { }
            }) { IsBackground = true }.Start();
        }

        static void Bitti(Form f, LinkLabel lnk, string eskiYazi, string yeniExe, string hata, string exe, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            indiriliyor = false;
            if (!lnk.IsDisposed) { lnk.Text = eskiYazi; lnk.Enabled = true; }
            if (yeniExe == null)
            {
                if (MessageBox.Show(f, Dil.T("Yeni sürüm indirilemedi:\n", "The new version could not be downloaded:\n", "Die neue Version konnte nicht geladen werden:\n") + hata +
                        Dil.T("\n\nSürüm sayfası tarayıcıda açılsın mı?", "\n\nOpen the release page in the browser?", "\n\nRelease-Seite im Browser öffnen?"),
                        baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) SayfayiAc();
                return;
            }
            if (mesgul != null && mesgul())
            {
                MessageBox.Show(f, mesgulYazi + "\n\n" + Dil.T("Yeni sürüm indirildi: ", "The new version was downloaded: ", "Die neue Version wurde geladen: ") + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try { Process.Start(new ProcessStartInfo(yeniExe, "--eskisini-sil \"" + exe + "\"") { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(yeniExe) }); }
            catch (Exception ex)
            {
                MessageBox.Show(f, Dil.T("Yeni sürüm açılamadı:\n", "The new version could not be started:\n", "Die neue Version konnte nicht gestartet werden:\n") + ex.Message + "\n\n" + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Application.Exit();
        }
    }

    static class Program
    {
        public static bool Yeniden;
        public static Point? SonKonum; // dil değişince pencere aynı yerde açılsın
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            { var ar = Environment.GetCommandLineArgs(); if (ar.Length > 2 && ar[1] == "--ekran") { Environment.Exit(EkranGoruntusu(ar.Skip(1).ToArray())); return; } }
            Dil.Yukle(MainForm.AyarDosyasi);
            if (!IsAdmin())
            {
                try { Process.Start(new ProcessStartInfo(Application.ExecutablePath) { UseShellExecute = true, Verb = "runas" }); }
                catch
                {
                    MessageBox.Show(Dil.T("Bu program adres değiştirebilmek için yönetici izni ister.\n\nLütfen açılan pencerede \"Evet\"e tıklayın.", "This program needs administrator rights to change addresses.\n\nPlease click \"Yes\" in the window that opens.", "Dieses Programm benötigt Administratorrechte, um Adressen zu ändern.\n\nBitte klicken Sie im folgenden Fenster auf \"Ja\"."),
                        "Technoscope IP Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }
            try { if (Environment.OSVersion.Version.Major >= 6) SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Dil.Yukle(MainForm.AyarDosyasi);
            Tema.Yukle(MainForm.AyarDosyasi);
            Guncelleme.EskiyiSil();
            do { Yeniden = false; Application.Run(new MainForm()); } while (Yeniden);
        }

        // Web sitesi için örnek verili ekran görüntüsü:  --ekran dosya.png tr|en|de acik|koyu
        static int EkranGoruntusu(string[] a)
        {
            try
            {
                Dil.K = Math.Max(0, Array.IndexOf(Dil.Kodlar, a.Length > 2 ? a[2] : "tr"));
                Tema.Koyu = a.Length > 3 && a[3] == "koyu";
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var f = new MainForm { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), ShowInTaskbar = false })
                {
                    f.Show();
                    for (int i = 0; i < 30; i++) { Application.DoEvents(); Thread.Sleep(20); }
                    f.DemoGoster();
                    for (int i = 0; i < 10; i++) { Application.DoEvents(); Thread.Sleep(20); }
                    f.Refresh(); Application.DoEvents();
                    using (var tum = new Bitmap(f.Width, f.Height))
                    {
                        f.DrawToBitmap(tum, new Rectangle(Point.Empty, f.Size));
                        var ic = f.PointToScreen(Point.Empty);
                        var kayma = new Point(ic.X - f.Left, ic.Y - f.Top);
                        using (var b = tum.Clone(new Rectangle(kayma, f.ClientSize), tum.PixelFormat))
                            b.Save(a[1], System.Drawing.Imaging.ImageFormat.Png);
                    }
                    f.Close();
                }
                return 0;
            }
            catch (Exception ex) { Console.WriteLine(ex); return 1; }
        }

        static bool IsAdmin()
        {
            try { return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator); }
            catch { return false; }
        }
    }

    class AdapterItem
    {
        public NetworkInterface Nic;
        public override string ToString()
        {
            string durum = Nic.OperationalStatus == OperationalStatus.Up ? Dil.T("bağlı", "connected", "verbunden") : Dil.T("bağlı değil", "not connected", "nicht verbunden");
            string tur = Nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ? "Wi-Fi" : Dil.T("Kablolu", "Wired", "Kabel");
            return Nic.Name + "   (" + tur + ", " + durum + ")";
        }
    }

    // Kaydedilen bir ayar (sık kullanılan ya da son kullanılan)
    class Ayar
    {
        public bool Favori;
        public string Ad = "";
        public string Mod = "S";   // S = statik, A = Dante 169.254, D = DHCP
        public string Ip = "", Mask = "", Gw = "";

        public string Satir()
        {
            return string.Join("|", new[] { Favori ? "F" : "R", Temizle(Ad), Mod, Ip, Mask, Gw });
        }
        static string Temizle(string s) { return (s ?? "").Replace("|", " "); }

        public static Ayar Oku(string satir)
        {
            var p = satir.Split(new[] { '|' });
            if (p.Length < 6) return null;
            return new Ayar { Favori = p[0] == "F", Ad = p[1], Mod = p[2], Ip = p[3], Mask = p[4], Gw = p[5] };
        }

        public string Ozet()
        {
            if (Mod == "D") return Dil.T("Otomatik IP (DHCP)", "Automatic IP (DHCP)", "Automatische IP (DHCP)");
            string s = (Mod == "A" ? "Dante 169.254: " : Dil.T("Statik: ", "Static: ", "Statisch: ")) + Ip + " / " + Mask;
            if (Gw != "") s += "  gw " + Gw;
            return s;
        }

        public override string ToString()
        {
            return Favori ? "★  " + Ad + "  —  " + Ozet() : Dil.T("Son: ", "Recent: ", "Zuletzt: ") + Ozet();
        }

        public bool AyniMi(Ayar b) { return Mod == b.Mod && Ip == b.Ip && Mask == b.Mask && Gw == b.Gw; }
    }

    // Cihazın adını (mDNS / NetBIOS / DNS) ve üreticisini (MAC) bulur
    static class CihazBilgi
    {
        static Dictionary<string, string> oui;
        static readonly object kilit = new object();

        public static string Uretici(string mac)
        {
            if (string.IsNullOrEmpty(mac) || mac.Length < 8) return "";
            lock (kilit)
            {
                if (oui == null)
                {
                    oui = new Dictionary<string, string>();
                    try
                    {
                        using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("oui.gz"))
                        using (var g = new GZipStream(s, CompressionMode.Decompress))
                        using (var r = new StreamReader(g, Encoding.UTF8))
                        {
                            string l;
                            while ((l = r.ReadLine()) != null)
                            {
                                int i = l.IndexOf('\t');
                                if (i == 6) oui[l.Substring(0, 6)] = l.Substring(7);
                            }
                        }
                    }
                    catch { }
                }
            }
            string k = mac.Replace(":", "").Replace("-", "").ToUpperInvariant();
            if (k.Length < 6) return "";
            string v;
            if (oui.TryGetValue(k.Substring(0, 6), out v)) return v;
            // İlk baytın 2. biti açıksa adres uydurmadır (iPhone/Android "özel Wi-Fi adresi")
            int ilk;
            if (int.TryParse(k.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out ilk) && (ilk & 0x02) != 0)
                return Dil.T("Gizli MAC (telefon/tablet)", "Private MAC (phone/tablet)", "Private MAC (Handy/Tablet)");
            return "";
        }

        public static string Ad(IPAddress ip)
        {
            string n = Mdns(ip);
            if (string.IsNullOrEmpty(n)) n = NetBios(ip);
            if (string.IsNullOrEmpty(n)) n = Dns(ip);
            return n ?? "";
        }

        static byte[] Gonder(IPAddress ip, int port, byte[] istek, int bekleMs)
        {
            try
            {
                using (var u = new UdpClient(0))
                {
                    u.Client.ReceiveTimeout = bekleMs;
                    u.Send(istek, istek.Length, new IPEndPoint(ip, port));
                    var uc = new IPEndPoint(IPAddress.Any, 0);
                    return u.Receive(ref uc);
                }
            }
            catch { return null; }
        }

        // Dante cihazları ve Apple/Linux cihazları mDNS ile cevap verir
        static string Mdns(IPAddress ip)
        {
            var b = ip.GetAddressBytes();
            var q = new List<byte> { 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0 };
            foreach (var lbl in new[] { b[3].ToString(), b[2].ToString(), b[1].ToString(), b[0].ToString(), "in-addr", "arpa" })
            {
                q.Add((byte)lbl.Length); q.AddRange(Encoding.ASCII.GetBytes(lbl));
            }
            q.AddRange(new byte[] { 0, 0, 12, 0x80, 1 });
            var c = Gonder(ip, 5353, q.ToArray(), 700);
            if (c == null || c.Length < 12) return null;
            try
            {
                int qd = (c[4] << 8) | c[5], an = (c[6] << 8) | c[7];
                int o = 12;
                for (int i = 0; i < qd; i++) { AdOku(c, ref o); o += 4; }
                for (int i = 0; i < an; i++)
                {
                    AdOku(c, ref o);
                    int tip = (c[o] << 8) | c[o + 1];
                    int len = (c[o + 8] << 8) | c[o + 9];
                    int veri = o + 10;
                    if (tip == 12) { int v = veri; var ad = AdOku(c, ref v); return Temizle(ad); }
                    o = veri + len;
                }
            }
            catch { }
            return null;
        }

        static string AdOku(byte[] c, ref int o)
        {
            var parca = new List<string>();
            int pos = o; bool atladi = false; int sayac = 0;
            while (pos < c.Length && sayac++ < 64)
            {
                int l = c[pos];
                if (l == 0) { pos++; break; }
                if ((l & 0xC0) == 0xC0)
                {
                    int hedef = ((l & 0x3F) << 8) | c[pos + 1];
                    if (!atladi) o = pos + 2;
                    atladi = true; pos = hedef; continue;
                }
                parca.Add(Encoding.UTF8.GetString(c, pos + 1, l));
                pos += l + 1;
            }
            if (!atladi) o = pos;
            return string.Join(".", parca);
        }

        static string Temizle(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return null;
            ad = ad.TrimEnd(new[] { '.' });
            if (ad.EndsWith(".local", StringComparison.OrdinalIgnoreCase)) ad = ad.Substring(0, ad.Length - 6);
            return ad;
        }

        // Windows bilgisayarları NetBIOS ile adını söyler
        static string NetBios(IPAddress ip)
        {
            var q = new List<byte> { 0x13, 0x37, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0x20, (byte)'C', (byte)'K' };
            for (int i = 0; i < 30; i++) q.Add((byte)'A');
            q.AddRange(new byte[] { 0, 0, 0x21, 0, 1 });
            var c = Gonder(ip, 137, q.ToArray(), 700);
            if (c == null || c.Length < 57) return null;
            try
            {
                int adet = c[56];
                for (int i = 0; i < adet; i++)
                {
                    int o = 57 + i * 18;
                    if (o + 18 > c.Length) break;
                    int flag = (c[o + 16] << 8) | c[o + 17];
                    if (c[o + 15] == 0 && (flag & 0x8000) == 0)
                        return Encoding.ASCII.GetString(c, o, 15).Trim();
                }
            }
            catch { }
            return null;
        }

        static string Dns(IPAddress ip)
        {
            try
            {
                var t = System.Net.Dns.GetHostEntryAsync(ip);
                if (t.Wait(1200)) { var h = t.Result.HostName; return h != ip.ToString() ? Temizle(h.Split(new[] { '.' })[0]) : null; }
            }
            catch { }
            return null;
        }
    }

    class MaskItem
    {
        public int Prefix; public string Mask;
        public MaskItem(int p) { Prefix = p; uint v = p == 0 ? 0 : 0xFFFFFFFFu << (32 - p); Mask = (v >> 24) + "." + ((v >> 16) & 255) + "." + ((v >> 8) & 255) + "." + (v & 255); }
        public long Cihaz { get { return Prefix >= 31 ? 0 : (1L << (32 - Prefix)) - 2; } }
        public override string ToString()
        {
            string c = Cihaz >= 1000000 ? (Cihaz / 1000000.0).ToString("0.#") + Dil.T(" milyon", " million", " Mio.") : Cihaz.ToString("N0", Dil.Kultur);
            return Mask + "     /" + Prefix + "  ·  " + c + Dil.T(" cihaz", " devices", " Geräte");
        }
    }

    class MainForm : Form
    {
        static readonly Color Koyu = Tema.Baslik;
        static readonly Color Mavi = Tema.Mavi;
        static readonly Color AcikMavi = Color.FromArgb(150, 200, 255);
        static Color Zemin { get { return Tema.Zemin; } }
        static Color Yesil { get { return Tema.Yesil; } }
        static Color Kirmizi { get { return Tema.Kirmizi; } }
        static Color Metin { get { return Tema.Metin; } }

        protected override void OnLoad(EventArgs e) { Tema.Uygula(this); base.OnLoad(e); }

        internal static readonly string AyarDosyasi = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "IPAyarla.txt");

        [DllImport("iphlpapi.dll", ExactSpelling = true)]
        static extern int SendARP(uint destIp, uint srcIp, byte[] macAddr, ref int physicalAddrLen);

        ComboBox cmbKart, cmbHizli;
        Label lblMevcut, lblDurum, lblMusait;
        RadioButton rbStatik, rbApipa, rbDhcp;
        TextBox txtIp, txtGw;
        ComboBox cmbMask, cmbDavranis;
        ListBox lstEk;
        Button btnEkEkle, btnEkSil;
        Button btnListe;
        List<IPAddress> sonTaramaAdresleri = new List<IPAddress>();
        Dictionary<string, string> sonTaramaDolu = new Dictionary<string, string>();
        Dictionary<string, string> sonTaramaAd = new Dictionary<string, string>();
        Button btnUygula, btnYenile, btnKapat, btnBul, btnKontrol, btnFavEkle, btnFavSil;
        List<Ayar> ayarlar = new List<Ayar>();
        bool doldururken;

        public MainForm()
        {
            Text = "Technoscope IP Setup" + " v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            if (Program.SonKonum.HasValue) { StartPosition = FormStartPosition.Manual; Location = Program.SonKonum.Value; }
            else StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(560, 830);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // ---- Başlık ----
            var header = new Panel { Location = new Point(0, 0), Size = new Size(560, 118), BackColor = Koyu, Tag = "baslik" };
            Controls.Add(header);
            var pic = new PictureBox { Location = new Point(16, 11), Size = new Size(96, 96), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Koyu };
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
                if (s != null) pic.Image = Image.FromStream(s);
            }
            catch { }
            header.Controls.Add(pic);
            var cmbDil = new ComboBox { Location = new Point(444, 12), Size = new Size(102, 24), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f) };
            cmbDil.Items.AddRange(Dil.Adlar);
            cmbDil.SelectedIndex = Dil.K;
            cmbDil.SelectedIndexChanged += (o, e) =>
            {
                if (cmbDil.SelectedIndex == Dil.K) return;
                Dil.K = cmbDil.SelectedIndex;
                AyarlariKaydet();
                Program.Yeniden = true;
                Program.SonKonum = Location;
                BeginInvoke((Action)Close);
            };
            header.Controls.Add(cmbDil);
            header.Controls.Add(Tema.Dugmesi(new Point(408, 12), () =>
            {
                AyarlariKaydet();
                Program.Yeniden = true;
                Program.SonKonum = Location;
                BeginInvoke((Action)Close);
            }));
            var btnYardim = new Button
            {
                Text = "?", Location = new Point(372, 12), Size = new Size(30, 24), Tag = "sabit", FlatStyle = FlatStyle.Flat, BackColor = Tema.Baslik, ForeColor = Color.White,
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), TabStop = false
            };
            btnYardim.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(btnYardim, Dil.T("Kılavuz (F1)", "Manual (F1)", "Handbuch (F1)"));
            btnYardim.Click += (o, e) => KilavuzForm.Goster(null);
            header.Controls.Add(btnYardim);
            KeyPreview = true;
            KeyDown += (o, e) => { if (e.KeyCode == Keys.F1) { e.Handled = true; KilavuzForm.Goster(null); } };
            SosyalEkle(header);
            header.Controls.Add(new Label { Text = "IP Setup", Location = new Point(126, 22), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 20f), BackColor = Koyu });
            header.Controls.Add(new Label { Text = Dil.T("Dante ve ses ağları için hızlı IP aracı", "Quick IP tool for Dante and audio networks", "Schnelles IP-Tool für Dante- und Audionetze"), Location = new Point(129, 64), AutoSize = true, ForeColor = AcikMavi, Font = new Font("Segoe UI", 10.5f), BackColor = Koyu });
            var lblBy = new Label { Text = "by Kamil Özgen  ·  Technoscope  ·  v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2), Location = new Point(129, 86), AutoSize = true, ForeColor = Color.FromArgb(120, 140, 170), Font = new Font("Segoe UI", 9f), BackColor = Koyu };
            header.Controls.Add(lblBy);
            Guncelleme.Bagla(this, lblBy, null, "Technoscope IP Setup", null);

            // ---- Açıklama ----
            Controls.Add(new Label
            {
                Text = Dil.T("Ağ kartınıza tek tıkla statik IP, Dante için 169.254 adresi ya da otomatik IP (DHCP) verin. ", "Give your network card a static IP, a 169.254 address for Dante or automatic IP (DHCP) with one click. ", "Statische IP, 169.254-Adresse für Dante oder automatische IP (DHCP) mit einem Klick setzen. ") +
                       Dil.T("Program boş adresi kendisi bulur, sık kullandığınız ayarları hatırlar.", "The program finds free addresses itself and remembers your settings.", "Das Programm findet freie Adressen selbst und merkt sich Ihre Einstellungen."),
                Location = new Point(16, 128), Size = new Size(528, 40), ForeColor = Color.FromArgb(60, 70, 85)
            });

            // ---- 1. Ağ kartı ----
            var g1 = Grup(Dil.T("1.  Ağ kartı", "1.  Network card", "1.  Netzwerkkarte"), 172, 150);
            cmbKart = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(14, 28), Size = new Size(390, 26) };
            cmbKart.SelectedIndexChanged += (o, e) => { MevcutuGoster(); if (alanlariDoldur) AlanlariKarttanDoldur(); };
            g1.Controls.Add(cmbKart);
            btnYenile = new Button { Text = Dil.T("Yenile", "Refresh", "Aktualisieren"), Location = new Point(414, 27), Size = new Size(100, 28), FlatStyle = FlatStyle.System };
            btnYenile.Click += (o, e) => KartlariYukle(true);
            g1.Controls.Add(btnYenile);
            lblMevcut = new Label { Location = new Point(14, 62), Size = new Size(500, 48), ForeColor = Metin, Font = new Font("Consolas", 9.5f) };
            g1.Controls.Add(lblMevcut);
            g1.Controls.Add(new Label { Text = Dil.T("IP kutusuna ne gelsin?", "Fill the IP box with:", "IP-Feld füllen mit:"), Location = new Point(14, 117), AutoSize = true });
            cmbDavranis = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(200, 113), Size = new Size(314, 26) };
            cmbDavranis.Items.AddRange(new object[] { Dil.T("Kartın şu anki adresi", "Card's current address", "Aktuelle Adresse der Karte"), Dil.T("İlk boş adres (ağı tarar)", "First free address (scans)", "Erste freie Adresse (Scan)"), Dil.T("Boş kalsın", "Leave empty", "Leer lassen") });
            cmbDavranis.SelectedIndex = 0;
            cmbDavranis.SelectedIndexChanged += (o, e) => { if (doldururken) return; AyarlariKaydet(); if (!rbStatik.Checked) rbStatik.Checked = true; AlanlariKarttanDoldur(); };
            g1.Controls.Add(cmbDavranis);

            // ---- Hızlı seçim: sık kullanılanlar ve son 3 ----
            var gh = Grup(Dil.T("Sık kullanılanlar ve son kullanılanlar", "Favourites and recent", "Favoriten und zuletzt verwendet"), 330, 66);
            cmbHizli = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(14, 28), Size = new Size(300, 26) };
            cmbHizli.SelectedIndexChanged += (o, e) => HizliSec();
            gh.Controls.Add(cmbHizli);
            btnFavEkle = new Button { Text = Dil.T("★ Kaydet", "★ Save", "★ Speichern"), Location = new Point(322, 27), Size = new Size(96, 28), FlatStyle = FlatStyle.System };
            btnFavEkle.Click += (o, e) => FavoriEkle();
            gh.Controls.Add(btnFavEkle);
            btnFavSil = new Button { Text = Dil.T("Sil", "Delete", "Löschen"), Location = new Point(424, 27), Size = new Size(90, 28), FlatStyle = FlatStyle.System };
            btnFavSil.Click += (o, e) => AyarSil();
            gh.Controls.Add(btnFavSil);

            // ---- 2. Ne yapmak istiyorsunuz ----
            var g2 = Grup(Dil.T("2.  Ne yapmak istiyorsunuz?", "2.  What do you want to do?", "2.  Was möchten Sie tun?"), 404, 112);
            rbStatik = new RadioButton { Text = Dil.T("Statik IP ver (adresi ben yazacağım)", "Set static IP (I'll type the address)", "Statische IP setzen (Adresse selbst eingeben)"), Location = new Point(14, 26), AutoSize = true };
            rbApipa = new RadioButton { Text = Dil.T("Dante için 169.254 statik IP ver (DHCP olmayan Dante ağları)", "Static 169.254 IP for Dante (Dante networks without DHCP)", "Statische 169.254-IP für Dante (Dante-Netze ohne DHCP)"), Location = new Point(14, 52), AutoSize = true };
            rbDhcp = new RadioButton { Text = Dil.T("Otomatik IP'ye dön (DHCP)", "Back to automatic IP (DHCP)", "Zurück zu automatischer IP (DHCP)"), Location = new Point(14, 78), AutoSize = true };
            foreach (var rb in new[] { rbStatik, rbApipa, rbDhcp }) { rb.CheckedChanged += ModDegisti; g2.Controls.Add(rb); }

            // ---- 3. Adres ----
            var g3 = Grup(Dil.T("3.  Adres", "3.  Address", "3.  Adresse"), 524, 234);
            g3.Controls.Add(new Label { Text = Dil.T("IP adresi", "IP address", "IP-Adresse"), Location = new Point(14, 31), AutoSize = true });
            txtIp = new TextBox { Location = new Point(180, 28), Size = new Size(138, 26) };
            txtIp.TextChanged += (o, e) => { if (!doldururken) lblMusait.Text = ""; };
            g3.Controls.Add(txtIp);
            btnKontrol = new Button { Text = Dil.T("Müsait mi?", "Free?", "Frei?"), Location = new Point(324, 27), Size = new Size(84, 28), FlatStyle = FlatStyle.System };
            btnKontrol.Click += async (o, e) => await AdresKontrol();
            g3.Controls.Add(btnKontrol);
            btnBul = new Button { Text = Dil.T("Boş adres bul", "Find free IP", "Freie IP finden"), Location = new Point(412, 27), Size = new Size(104, 28), FlatStyle = FlatStyle.System };
            btnBul.Click += async (o, e) => await BosAdresBul(true);
            g3.Controls.Add(btnBul);
            btnListe = new Button { Text = Dil.T("Listeyi aç…", "Open list…", "Liste öffnen…"), Location = new Point(412, 60), Size = new Size(104, 28), FlatStyle = FlatStyle.System, Visible = false };
            btnListe.Click += (o, e) => ListeyiAc();
            g3.Controls.Add(btnListe);
            lblMusait = new Label { Location = new Point(14, 58), Size = new Size(392, 36), ForeColor = Metin, Font = new Font("Segoe UI", 8.5f) };
            g3.Controls.Add(lblMusait);
            g3.Controls.Add(new Label { Text = Dil.T("Subnet mask", "Subnet mask", "Subnetzmaske"), Location = new Point(14, 101), AutoSize = true });
            cmbMask = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(180, 98), Size = new Size(336, 26) };
            foreach (int pr in new[] { 8, 16, 20, 22, 23, 24, 25, 26, 27, 28, 29, 30 }) cmbMask.Items.Add(new MaskItem(pr));
            g3.Controls.Add(cmbMask);
            g3.Controls.Add(new Label { Text = Dil.T("Gateway (isteğe bağlı)", "Gateway (optional)", "Gateway (optional)"), Location = new Point(14, 135), AutoSize = true });
            txtGw = new TextBox { Location = new Point(180, 132), Size = new Size(138, 26) };
            g3.Controls.Add(txtGw);
            g3.Controls.Add(new Label { Text = Dil.T("Ek IP adresleri", "Extra IP addresses", "Zusätzliche IPs"), Location = new Point(14, 172), AutoSize = true });
            lstEk = new ListBox { Location = new Point(180, 168), Size = new Size(226, 54), Font = new Font("Consolas", 9f) };
            g3.Controls.Add(lstEk);
            btnEkEkle = new Button { Text = Dil.T("Ek IP ekle…", "Add extra IP…", "IP hinzufügen…"), Location = new Point(412, 166), Size = new Size(104, 28), FlatStyle = FlatStyle.System };
            btnEkEkle.Click += async (o, e) => await EkIpEkle();
            g3.Controls.Add(btnEkEkle);
            btnEkSil = new Button { Text = Dil.T("Kaldır", "Remove", "Entfernen"), Location = new Point(412, 196), Size = new Size(104, 28), FlatStyle = FlatStyle.System };
            btnEkSil.Click += async (o, e) => await EkIpSil();
            g3.Controls.Add(btnEkSil);

            // ---- Düğmeler ve durum ----
            btnUygula = new Button { Text = Dil.T("Uygula", "Apply", "Übernehmen"), Location = new Point(316, 774), Size = new Size(116, 36), BackColor = Mavi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Tag = "sabit", Font = new Font("Segoe UI Semibold", 10.5f) };
            btnUygula.FlatAppearance.BorderSize = 0;
            btnUygula.Click += async (o, e) => await Uygula();
            btnKapat = new Button { Text = Dil.T("Kapat", "Close", "Schließen"), Location = new Point(440, 774), Size = new Size(104, 36), FlatStyle = FlatStyle.System };
            btnKapat.Click += (o, e) => Close();
            Controls.Add(btnUygula); Controls.Add(btnKapat);
            lblDurum = new Label { Location = new Point(16, 770), Size = new Size(290, 44), ForeColor = Metin };
            Controls.Add(lblDurum);

            rbStatik.Checked = true;
            AyarlariYukle();
            KartlariYukle(true);
        }

        GroupBox Grup(string baslik, int y, int h)
        {
            var g = new GroupBox { Text = baslik, Location = new Point(16, y), Size = new Size(528, h), Font = new Font("Segoe UI Semibold", 9.5f) };
            Controls.Add(g);
            g.ControlAdded += (o, e) => { if (e.Control.Font.Name == "Segoe UI Semibold") e.Control.Font = new Font("Segoe UI", 9.5f); };
            return g;
        }

        // ================= Mod ve alanlar =================
        void ModDegisti(object sender, EventArgs e)
        {
            if (doldururken) return;
            if (rbStatik.Checked)
            {
                AlanlariAc(true, true, true);
                if (txtIp.Text == "" || txtIp.Text.StartsWith("169.254.")) AlanlariKarttanDoldur();
                if (cmbMask.SelectedItem == null || MaskMetni() == "255.255.0.0" && !txtIp.Text.StartsWith("169.254.")) MaskSec("255.255.255.0");
            }
            else if (rbApipa.Checked)
            {
                AlanlariAc(true, false, false);
                if (!txtIp.Text.StartsWith("169.254.")) txtIp.Text = "169.254.100.20";
                MaskSec("255.255.0.0"); txtGw.Text = "";
            }
            else AlanlariAc(false, false, false);
        }

        void MaskSec(string m)
        {
            int pr;
            IPAddress a;
            if (Ipv4Mu(m, out a) && MaskGecerli(a)) pr = 32 - (int)Math.Round(Math.Log(~SayiyaCevir(a) + 1.0, 2));
            else return;
            foreach (MaskItem it in cmbMask.Items) if (it.Prefix == pr) { cmbMask.SelectedItem = it; return; }
            var yeni = new MaskItem(pr);
            int i = 0;
            while (i < cmbMask.Items.Count && ((MaskItem)cmbMask.Items[i]).Prefix < pr) i++;
            cmbMask.Items.Insert(i, yeni);
            cmbMask.SelectedItem = yeni;
        }

        string MaskMetni() { var it = cmbMask.SelectedItem as MaskItem; return it != null ? it.Mask : ""; }

        void AlanlariAc(bool ip, bool mask, bool gw)
        {
            txtIp.Enabled = btnBul.Enabled = btnKontrol.Enabled = ip;
            cmbMask.Enabled = mask; txtGw.Enabled = gw;
        }

        // ================= Ağ kartları =================
        bool alanlariDoldur = true;

        // Seçili kartın ağına göre adres alanlarını yenile, eski tarama sonucunu temizle
        // ---- Ekran görüntüsü için örnek veri (--ekran) ----
        public void DemoGoster()
        {
            doldururken = true;
            cmbKart.Items.Clear();
            cmbKart.Items.Add("Ethernet   (" + Dil.T("Kablolu, bağlı", "Wired, connected", "Kabel, verbunden") + ")");
            cmbKart.SelectedIndex = 0;
            rbStatik.Checked = true;
            txtIp.Text = "192.168.1.50"; MaskSec("255.255.255.0"); txtGw.Text = "192.168.1.1";
            lstEk.Items.Clear(); lstEk.Items.Add("169.254.20.50 / 255.255.0.0");
            lblMevcut.Text = Dil.T("Şu an : ", "Now   : ", "Jetzt : ") + Dil.T("Statik", "Static", "Statisch") +
                             "\nIP    : 192.168.1.20   Mask: 255.255.255.0\nGateway: 192.168.1.1";
            doldururken = false;
            Musait(Dil.T("✓ 192.168.1.50 boş.", "✓ 192.168.1.50 is free.", "✓ 192.168.1.50 ist frei."), Yesil);
            lblDurum.Text = "";
            ActiveControl = null;
        }

        void AlanlariKarttanDoldur()
        {
            sonTaramaAdresleri = new List<IPAddress>();
            sonTaramaDolu = new Dictionary<string, string>();
            btnListe.Visible = false;
            lblMusait.Text = "";
            IPAddress ip, mask;
            if (!KartAdresi(SeciliKart(), out ip, out mask)) return;
            if (!rbStatik.Checked) return;
            int davranis = cmbDavranis.SelectedIndex;
            doldururken = true;
            txtIp.Text = davranis == 2 ? "" : ip.ToString();
            MaskSec(mask.ToString());
            txtGw.Text = "";
            doldururken = false;
            if (davranis == 1 && SeciliKart() != null && SeciliKart().OperationalStatus == OperationalStatus.Up)
                BeginInvoke((Action)(async () => await BosAdresBul()));
        }

        void KartlariYukle(bool doldur)
        {
            alanlariDoldur = doldur;
            string onceki = cmbKart.SelectedItem is AdapterItem ? ((AdapterItem)cmbKart.SelectedItem).Nic.Name : null;
            cmbKart.Items.Clear();
            var kartlar = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Loopback && n.NetworkInterfaceType != NetworkInterfaceType.Tunnel && n.Supports(NetworkInterfaceComponent.IPv4))
                .OrderBy(n => n.NetworkInterfaceType == NetworkInterfaceType.Ethernet ? 0 : 1)
                .ThenBy(n => n.OperationalStatus == OperationalStatus.Up ? 0 : 1)
                .ThenBy(n => n.Name);
            foreach (var n in kartlar) cmbKart.Items.Add(new AdapterItem { Nic = n });
            int sec = 0;
            for (int i = 0; i < cmbKart.Items.Count; i++)
                if (((AdapterItem)cmbKart.Items[i]).Nic.Name == onceki) sec = i;
            if (cmbKart.Items.Count > 0) cmbKart.SelectedIndex = sec;
            else lblMevcut.Text = Dil.T("Ağ kartı bulunamadı.", "No network card found.", "Keine Netzwerkkarte gefunden.");
            alanlariDoldur = true;
        }

        NetworkInterface SeciliKart()
        {
            var item = cmbKart.SelectedItem as AdapterItem;
            if (item == null) return null;
            return NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(n => n.Id == item.Nic.Id) ?? item.Nic;
        }

        // Kartın şu anki IPv4 adresi ve maskesi
        static bool KartAdresi(NetworkInterface n, out IPAddress ip, out IPAddress mask)
        {
            ip = null; mask = null;
            if (n == null) return false;
            try
            {
                var a = n.GetIPProperties().UnicastAddresses.FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork);
                if (a == null || a.IPv4Mask == null) return false;
                ip = a.Address; mask = a.IPv4Mask;
                return true;
            }
            catch { return false; }
        }

        void MevcutuGoster()
        {
            var n = SeciliKart();
            if (n == null) { lblMevcut.Text = ""; return; }
            try
            {
                var p = n.GetIPProperties();
                bool dhcp = false;
                try { dhcp = p.GetIPv4Properties().IsDhcpEnabled; } catch { }
                IPAddress ip, mask;
                KartAdresi(n, out ip, out mask);
                var gw = p.GatewayAddresses.FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork);
                string sIp = ip != null ? ip.ToString() : "-";
                string mod = dhcp ? Dil.T("Otomatik (DHCP)", "Automatic (DHCP)", "Automatisch (DHCP)") : Dil.T("Statik", "Static", "Statisch");
                if (dhcp && sIp.StartsWith("169.254.")) mod = Dil.T("Otomatik, DHCP bulunamadı (APIPA)", "Automatic, no DHCP found (APIPA)", "Automatisch, kein DHCP gefunden (APIPA)");
                lstEk.Items.Clear();
                var tum = p.UnicastAddresses.Where(u => u.Address.AddressFamily == AddressFamily.InterNetwork).ToList();
                foreach (var u in tum.Skip(1)) lstEk.Items.Add(u.Address + " / " + (u.IPv4Mask != null ? u.IPv4Mask.ToString() : "?"));
                if (lstEk.Items.Count == 0) lstEk.Items.Add(Dil.T("(ek IP yok)", "(no extra IP)", "(keine zusätzliche IP)"));
                lblMevcut.Text = Dil.T("Şu an : ", "Now   : ", "Jetzt : ") + mod + "\nIP    : " + sIp + "   Mask: " + (mask != null ? mask.ToString() : "-") +
                                 "\nGateway: " + (gw != null ? gw.Address.ToString() : Dil.T("yok", "none", "keins"));
            }
            catch (Exception ex) { lblMevcut.Text = Dil.T("Bilgi okunamadı: ", "Could not read info: ", "Info nicht lesbar: ") + ex.Message; }
        }

        // ================= Yardımcılar =================
        static bool Ipv4Mu(string s, out IPAddress ip)
        {
            s = (s ?? "").Trim();
            return IPAddress.TryParse(s, out ip) && ip.AddressFamily == AddressFamily.InterNetwork && s.Count(c => c == '.') == 3;
        }

        static uint SayiyaCevir(IPAddress a)
        {
            var b = a.GetAddressBytes();
            return ((uint)b[0] << 24) | ((uint)b[1] << 16) | ((uint)b[2] << 8) | b[3];
        }

        static IPAddress AdreseCevir(uint v)
        {
            return new IPAddress(new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v });
        }

        static bool MaskGecerli(IPAddress m)
        {
            uint v = SayiyaCevir(m);
            if (v == 0) return false;
            uint ters = ~v;
            return (ters & (ters + 1)) == 0;
        }

        // ARP ile adres kullanımda mı? (ping'e kapalı cihazları da yakalar; sadece aynı ağda çalışır)
        internal static string Sorgula(IPAddress hedef)
        {
            try
            {
                var mac = new byte[6]; int len = 6;
                uint dst = BitConverter.ToUInt32(hedef.GetAddressBytes(), 0);
                if (SendARP(dst, 0, mac, ref len) == 0 && len > 0)
                    return string.Join(":", mac.Take(len).Select(x => x.ToString("X2")));
            }
            catch { }
            return null;
        }

        // Taranacak adres aynı ağda mı? Değilse sebebini döndürür.
        string AgKontrol(IPAddress hedef, out IPAddress kartIp)
        {
            IPAddress kartMask;
            kartIp = null;
            if (!KartAdresi(SeciliKart(), out kartIp, out kartMask))
                return Dil.T("Kartın şu an bir adresi yok. Kablo takılı mı?", "The card has no address. Is the cable plugged in?", "Die Karte hat keine Adresse. Ist das Kabel eingesteckt?");
            if ((SayiyaCevir(kartIp) & SayiyaCevir(kartMask)) != (SayiyaCevir(hedef) & SayiyaCevir(kartMask)))
                return Dil.T("Kart şu an ", "The card is in network ", "Die Karte ist im Netz ") + Blok(kartIp) + Dil.T(" ağında; ", "; ", "; ") + hedef + Dil.T(" bu ağda değil.", " is not in this network.", " ist nicht in diesem Netz.");
            return null;
        }

        static string Blok(IPAddress a)
        {
            var b = a.GetAddressBytes();
            return b[0] + "." + b[1] + "." + b[2] + ".x";
        }

        void Musait(string m, Color c) { lblMusait.ForeColor = c; lblMusait.Text = m; }

        // ================= Müsait mi? =================
        async Task AdresKontrol()
        {
            IPAddress ip, kartIp;
            if (!Ipv4Mu(txtIp.Text, out ip)) { Musait(Dil.T("Önce geçerli bir IP yazın.", "Enter a valid IP first.", "Bitte zuerst eine gültige IP eingeben."), Kirmizi); return; }
            string sorun = AgKontrol(ip, out kartIp);
            if (sorun != null) { Musait(sorun, Kirmizi); return; }
            if (ip.Equals(kartIp)) { Musait(Dil.T("Bu adres zaten bu bilgisayarda.", "This address is already on this computer.", "Diese Adresse hat dieser Computer bereits."), Yesil); return; }
            Musait(Dil.T("Kontrol ediliyor...", "Checking...", "Wird geprüft..."), Metin);
            btnKontrol.Enabled = false;
            string mac = await Task.Run(() => Sorgula(ip));
            btnKontrol.Enabled = true;
            if (mac == null) Musait("✓ " + ip + Dil.T(" müsait görünüyor.", " looks free.", " scheint frei zu sein."), Yesil);
            else
            {
                string ad = await Task.Run(() => CihazBilgi.Ad(ip));
                string ur = CihazBilgi.Uretici(mac);
                Musait("✗ " + ip + Dil.T(" kullanımda: ", " in use: ", " belegt: ") + (ad != "" ? ad : Dil.T("adı bilinmiyor", "name unknown", "Name unbekannt")) + (ur != "" ? " · " + ur : "") + "\n" + mac, Kirmizi);
            }
        }

        // ================= Boş adres bul =================
        bool taramaSuruyor;
        CancellationTokenSource taramaIptal;

        // Tarama sürerken aynı düğme "Durdur" olur
        async Task BosAdresBul(bool dugmeden = false)
        {
            if (taramaSuruyor)
            {
                if (dugmeden && taramaIptal != null && !taramaIptal.IsCancellationRequested)
                {
                    taramaIptal.Cancel();
                    btnBul.Enabled = false;
                    Musait(Dil.T("Durduruluyor...", "Stopping...", "Wird gestoppt..."), Metin);
                }
                return;
            }
            taramaSuruyor = true;
            taramaIptal = new CancellationTokenSource();
            btnBul.Text = Dil.T("■ Durdur", "■ Stop", "■ Stopp");
            try { await BosAdresBulIc(taramaIptal.Token); }
            finally
            {
                taramaSuruyor = false;
                btnBul.Text = Dil.T("Boş adres bul", "Find free IP", "Freie IP finden");
                btnBul.Enabled = btnKontrol.Enabled = btnUygula.Enabled = true;
            }
        }

        async Task BosAdresBulIc(CancellationToken iptal)
        {
            IPAddress ip, kartIp;
            if (!Ipv4Mu(txtIp.Text, out ip)) ip = null;
            IPAddress km;
            if (ip == null && KartAdresi(SeciliKart(), out kartIp, out km)) ip = kartIp;
            if (ip == null) { Musait(Dil.T("Önce bir IP yazın ya da kartı bir ağa bağlayın.", "Enter an IP or connect the card to a network first.", "Bitte IP eingeben oder Karte mit einem Netz verbinden."), Kirmizi); return; }
            string sorun = AgKontrol(ip, out kartIp);
            string not = "";
            if (sorun != null)
            {
                if (kartIp == null) { Musait(sorun, Kirmizi); return; }
                not = Dil.T(" (kartın ağı tarandı)", " (card's network was scanned)", " (Netz der Karte gescannt)");
                ip = kartIp;
            }

            // Yazılan adresin /24 bloğunu tara (x.x.x.1 - x.x.x.254)
            uint taban = SayiyaCevir(ip) & 0xFFFFFF00;
            var adresler = Enumerable.Range(1, 254).Select(i => AdreseCevir(taban + (uint)i)).ToList();
            var dolu = new ConcurrentDictionary<string, string>();
            btnKontrol.Enabled = btnUygula.Enabled = false;
            btnListe.Visible = false;
            Musait(Dil.T("Ağ taranıyor (", "Scanning network (", "Netz wird gescannt (") + AdreseCevir(taban + 1) + " – " + AdreseCevir(taban + 254) + Dil.T("), 10–20 saniye sürebilir...", "), may take 10–20 seconds...", "), dauert 10–20 Sekunden..."), Metin);
            try
            {
                await Task.Run(() =>
                {
                    Parallel.ForEach(adresler, new ParallelOptions { MaxDegreeOfParallelism = 64, CancellationToken = iptal }, a =>
                    {
                        if (a.Equals(kartIp)) { dolu[a.ToString()] = "bu bilgisayar"; return; }
                        var mac = Sorgula(a);
                        if (mac != null) dolu[a.ToString()] = mac;
                    });
                });
            }
            catch (OperationCanceledException)
            {
                // Yarım tarama yanlış "boş" gösterir, o yüzden sonucu kullanmıyoruz
                Musait(Dil.T("Tarama durduruldu.", "Scan stopped.", "Scan gestoppt."), Metin);
                return;
            }
            var adlar = new ConcurrentDictionary<string, string>();
            bool adlarYarim = false;
            if (dolu.Count > 0)
            {
                Musait(Dil.T("Cihaz adları sorgulanıyor (", "Querying device names (", "Gerätenamen werden abgefragt (") + dolu.Count + Dil.T(" cihaz)... İsterseniz Durdur'a basın, liste adsız da hazır.", " devices)... You can press Stop, the list is ready without names.", " Geräte)... Sie können Stopp drücken, die Liste ist auch ohne Namen fertig."), Metin);
                try
                {
                    await Task.Run(() =>
                    {
                        Parallel.ForEach(dolu.Keys.ToList(), new ParallelOptions { MaxDegreeOfParallelism = 32, CancellationToken = iptal }, k =>
                        {
                            adlar[k] = dolu[k] == "bu bilgisayar" ? Environment.MachineName : CihazBilgi.Ad(IPAddress.Parse(k));
                        });
                    });
                }
                catch (OperationCanceledException) { adlarYarim = true; }
            }
            sonTaramaAd = new Dictionary<string, string>(adlar);
            if (adlarYarim) not += Dil.T(" (cihaz adları yarıda kesildi)", " (device names incomplete)", " (Gerätenamen unvollständig)");

            // Yazılan adresten başlayarak ilk boş adres; Dante 169.254'te .0 ve .255 bloklarını kullanma
            int baslangic = (int)(SayiyaCevir(ip) & 0xFF);
            IPAddress bos = null;
            for (int k = 0; k < 254 && bos == null; k++)
            {
                int son = ((baslangic - 1 + k) % 254) + 1;
                var a = AdreseCevir(taban + (uint)son);
                if (!dolu.ContainsKey(a.ToString())) bos = a;
            }
            var liste = dolu.Keys.Select(IPAddress.Parse).OrderBy(SayiyaCevir).ToList();
            if (bos == null) { sonTaramaAdresleri = adresler; sonTaramaDolu = new Dictionary<string, string>(dolu); btnListe.Visible = true; Musait(Dil.T("Bu blokta boş adres bulunamadı (", "No free address in this block (", "Keine freie Adresse in diesem Block (") + liste.Count + Dil.T(" cihaz).", " devices).", " Geräte)."), Kirmizi); return; }
            doldururken = true; txtIp.Text = bos.ToString(); doldururken = false;
            sonTaramaAdresleri = adresler;
            sonTaramaDolu = new Dictionary<string, string>(dolu);
            btnListe.Visible = true;
            Musait(Dil.T("✓ Boş adres: ", "✓ Free address: ", "✓ Freie Adresse: ") + bos + not + Dil.T("\nKullanımda ", "\nIn use: ", "\nBelegt: ") + liste.Count + Dil.T(" adres, boş ", " addresses, free: ", " Adressen, frei: ") + (254 - liste.Count) + Dil.T(" adres.", " addresses.", " Adressen."), Yesil);
        }

        // Tarama sonucunu gerçek Excel dosyası (.xlsx) olarak kaydet
        void ExceleAktar(IWin32Window sahip, bool sadeceBos)
        {
            if (sonTaramaAdresleri.Count == 0) return;
            string blok = Blok(sonTaramaAdresleri[0]).Replace(".x", "");
            string kart = cmbKart.SelectedItem is AdapterItem ? ((AdapterItem)cmbKart.SelectedItem).Nic.Name : "";
            using (var d = new SaveFileDialog
            {
                Title = Dil.T("Tarama sonucunu kaydet", "Save scan result", "Scan-Ergebnis speichern"),
                Filter = Dil.T("Excel dosyası|*.xlsx", "Excel file|*.xlsx", "Excel-Datei|*.xlsx"),
                FileName = Dil.T("IP_Tarama_", "IP_Scan_", "IP_Scan_") + blok + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".xlsx",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            })
            {
                if (d.ShowDialog(sahip) != DialogResult.OK) return;
                try
                {
                    int dolu = sonTaramaAdresleri.Count(a => sonTaramaDolu.ContainsKey(a.ToString()));
                    var satirlar = new List<string[]>();
                    var stiller = new List<int[]>();
                    // stil: 0 normal, 1 başlık, 2 tablo başlığı, 3 kullanımda, 4 boş, 5 kalın etiket, 6 bu bilgisayar
                    satirlar.Add(new[] { Dil.T("Technoscope IP Setup – Tarama sonucu", "Technoscope IP Setup – Scan result", "Technoscope IP Setup – Scan-Ergebnis") }); stiller.Add(new[] { 1 });
                    satirlar.Add(new[] { Dil.T("Tarih", "Date", "Datum"), DateTime.Now.ToString("dd.MM.yyyy HH:mm") }); stiller.Add(new[] { 5, 0 });
                    satirlar.Add(new[] { Dil.T("Ağ kartı", "Network card", "Netzwerkkarte"), kart }); stiller.Add(new[] { 5, 0 });
                    satirlar.Add(new[] { Dil.T("Taranan blok", "Scanned block", "Gescannter Block"), blok + ".1 – " + blok + ".254" }); stiller.Add(new[] { 5, 0 });
                    satirlar.Add(new[] { Dil.T("Kullanımda", "In use", "Belegt"), dolu + Dil.T(" adres", " addresses", " Adressen") }); stiller.Add(new[] { 5, 0 });
                    satirlar.Add(new[] { Dil.T("Boş", "Free", "Frei"), (sonTaramaAdresleri.Count - dolu) + Dil.T(" adres", " addresses", " Adressen") }); stiller.Add(new[] { 5, 0 });
                    satirlar.Add(new string[0]); stiller.Add(new int[0]);
                    int baslikSatiri = satirlar.Count + 1;
                    satirlar.Add(new[] { Dil.T("IP adresi", "IP address", "IP-Adresse"), Dil.T("Durum", "Status", "Status"), Dil.T("Cihaz adı", "Device name", "Gerätename"), Dil.T("Üretici", "Manufacturer", "Hersteller"), Dil.T("Cihaz kimliği (MAC)", "Device ID (MAC)", "Geräte-ID (MAC)") }); stiller.Add(new[] { 2, 2, 2, 2, 2 });
                    foreach (var a in sonTaramaAdresleri)
                    {
                        string mac;
                        bool d2 = sonTaramaDolu.TryGetValue(a.ToString(), out mac);
                        if (sadeceBos && d2) continue;
                        bool ben = d2 && mac == "bu bilgisayar";
                        string durum = d2 ? (ben ? Dil.T("Bu bilgisayar", "This computer", "Dieser Computer") : Dil.T("Kullanımda", "In use", "Belegt")) : Dil.T("Boş", "Free", "Frei");
                        string ad; sonTaramaAd.TryGetValue(a.ToString(), out ad);
                        string mc = d2 && !ben ? mac : "";
                        satirlar.Add(new[] { a.ToString(), durum, ad ?? "", CihazBilgi.Uretici(mc), mc });
                        int s = ben ? 6 : d2 ? 3 : 4;
                        stiller.Add(new[] { s, s, s, s, s });
                    }
                    XlsxYaz(d.FileName, satirlar, stiller, new[] { 18.0, 15, 30, 32, 22 }, baslikSatiri);
                    if (MessageBox.Show(sahip, Dil.T("Kaydedildi:\n", "Saved:\n", "Gespeichert:\n") + d.FileName + Dil.T("\n\nŞimdi Excel'de açılsın mı?", "\n\nOpen in Excel now?", "\n\nJetzt in Excel öffnen?"), "Technoscope IP Setup",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        Process.Start(new ProcessStartInfo(d.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(sahip, Dil.T("Dosya kaydedilemedi:\n", "Could not save file:\n", "Datei konnte nicht gespeichert werden:\n") + ex.Message, "Technoscope IP Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        static string Xml(string s)
        {
            return System.Security.SecurityElement.Escape(s ?? "");
        }

        static void XlsxYaz(string yol, List<string[]> satirlar, List<int[]> stiller, double[] genislik, int baslikSatiri)
        {
            string harf = "ABCDEFGHIJ";
            var sh = new StringBuilder();
            sh.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sh.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
            sh.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"" + baslikSatiri + "\" topLeftCell=\"A" + (baslikSatiri + 1) + "\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
            sh.Append("<cols>");
            for (int i = 0; i < genislik.Length; i++)
                sh.Append("<col min=\"" + (i + 1) + "\" max=\"" + (i + 1) + "\" width=\"" + genislik[i].ToString(System.Globalization.CultureInfo.InvariantCulture) + "\" customWidth=\"1\"/>");
            sh.Append("</cols><sheetData>");
            for (int r = 0; r < satirlar.Count; r++)
            {
                sh.Append("<row r=\"" + (r + 1) + "\"" + (r == 0 ? " ht=\"22\" customHeight=\"1\"" : "") + ">");
                for (int c = 0; c < satirlar[r].Length; c++)
                {
                    string adr = harf[c].ToString() + (r + 1);
                    sh.Append("<c r=\"" + adr + "\" s=\"" + stiller[r][c] + "\" t=\"inlineStr\"><is><t xml:space=\"preserve\">" + Xml(satirlar[r][c]) + "</t></is></c>");
                }
                sh.Append("</row>");
            }
            sh.Append("</sheetData>");
            sh.Append("<autoFilter ref=\"A" + baslikSatiri + ":E" + satirlar.Count + "\"/>");
            sh.Append("<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.6\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/>");
            sh.Append("<pageSetup orientation=\"landscape\" fitToWidth=\"1\" fitToHeight=\"0\"/>");
            sh.Append("</worksheet>");

            string stil =
"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
"<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
"<fonts count=\"4\">" +
"<font><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
"<font><b/><sz val=\"14\"/><color rgb=\"FF1F4E79\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
"<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
"<font><b/><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
"</fonts>" +
"<fills count=\"6\">" +
"<fill><patternFill patternType=\"none\"/></fill>" +
"<fill><patternFill patternType=\"gray125\"/></fill>" +
"<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1F4E79\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
"<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFFADBD8\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
"<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFE2F0D9\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
"<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFDDEBF7\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
"</fills>" +
"<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border>" +
"<border><left style=\"thin\"><color rgb=\"FFD0D0D0\"/></left><right style=\"thin\"><color rgb=\"FFD0D0D0\"/></right><top style=\"thin\"><color rgb=\"FFD0D0D0\"/></top><bottom style=\"thin\"><color rgb=\"FFD0D0D0\"/></bottom><diagonal/></border></borders>" +
"<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
"<cellXfs count=\"7\">" +
"<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
"<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
"<xf numFmtId=\"0\" fontId=\"2\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
"<xf numFmtId=\"0\" fontId=\"0\" fillId=\"3\" borderId=\"1\" xfId=\"0\" applyFill=\"1\" applyBorder=\"1\"/>" +
"<xf numFmtId=\"0\" fontId=\"0\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyFill=\"1\" applyBorder=\"1\"/>" +
"<xf numFmtId=\"0\" fontId=\"3\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
"<xf numFmtId=\"0\" fontId=\"0\" fillId=\"5\" borderId=\"1\" xfId=\"0\" applyFill=\"1\" applyBorder=\"1\"/>" +
"</cellXfs>" +
"<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
"</styleSheet>";

            string tipler =
"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
"<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
"<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
"<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
"<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
"<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
"<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
"</Types>";
            string kokRels =
"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
"<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
"<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
"</Relationships>";
            string kitap =
"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
"<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
"<sheets><sheet name=\"IP Tarama\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
"<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">'IP Tarama'!$A$" + baslikSatiri + ":$E$" + satirlar.Count + "</definedName></definedNames>" +
"</workbook>";
            string kitapRels =
"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
"<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
"<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
"<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
"</Relationships>";

            if (File.Exists(yol)) File.Delete(yol);
            using (var fs = new FileStream(yol, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                Action<string, string> ekle = (ad, icerik) =>
                {
                    var e = zip.CreateEntry(ad, CompressionLevel.Optimal);
                    using (var w = new StreamWriter(e.Open(), new UTF8Encoding(false))) w.Write(icerik);
                };
                ekle("[Content_Types].xml", tipler);
                ekle("_rels/.rels", kokRels);
                ekle("xl/workbook.xml", kitap);
                ekle("xl/_rels/workbook.xml.rels", kitapRels);
                ekle("xl/styles.xml", stil);
                ekle("xl/worksheets/sheet1.xml", sh.ToString());
            }
        }

        void ListeyiAc()
        {
            if (sonTaramaAdresleri.Count == 0) return;
            using (var f = new Form { Text = Dil.T("Tarama sonucu – ", "Scan result – ", "Scan-Ergebnis – ") + Blok(sonTaramaAdresleri[0]), FormBorderStyle = FormBorderStyle.Sizable, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(760, 560), MinimizeBox = false, Font = Font, Icon = Icon, BackColor = Zemin })
            {
                f.Load += (o, e) => Tema.Uygula(f);
                f.Controls.Add(new Label { Text = Dil.T("Boş bir adrese çift tıklayın ya da seçip \"Bu adresi kullan\"a basın.", "Double-click a free address, or select it and press \"Use this address\".", "Freie Adresse doppelklicken oder auswählen und \"Adresse verwenden\" drücken."), Location = new Point(12, 10), Size = new Size(736, 20) });
                var cb = new CheckBox { Text = Dil.T("Sadece boş adresleri göster", "Show free addresses only", "Nur freie Adressen zeigen"), Location = new Point(12, 34), AutoSize = true };
                f.Controls.Add(cb);
                var lv = new ListView { View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false, Location = new Point(12, 60), Size = new Size(736, 440), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
                lv.Columns.Add(Dil.T("IP adresi", "IP address", "IP-Adresse"), 110); lv.Columns.Add(Dil.T("Durum", "Status", "Status"), 95); lv.Columns.Add(Dil.T("Cihaz adı", "Device name", "Gerätename"), 190); lv.Columns.Add(Dil.T("Üretici", "Manufacturer", "Hersteller"), 180); lv.Columns.Add("MAC", 135);
                f.Controls.Add(lv);
                Action doldur = () =>
                {
                    lv.BeginUpdate(); lv.Items.Clear();
                    foreach (var a in sonTaramaAdresleri)
                    {
                        string mac;
                        bool d = sonTaramaDolu.TryGetValue(a.ToString(), out mac);
                        if (cb.Checked && d) continue;
                        string ad; sonTaramaAd.TryGetValue(a.ToString(), out ad);
                        string mc = d && mac != "bu bilgisayar" ? mac : "";
                        var it = new ListViewItem(new[] { a.ToString(), d ? (mac == "bu bilgisayar" ? Dil.T("Bu bilgisayar", "This computer", "Dieser Computer") : Dil.T("Kullanımda", "In use", "Belegt")) : Dil.T("Boş", "Free", "Frei"), ad ?? "", CihazBilgi.Uretici(mc), mc });
                        it.BackColor = d ? Tema.SatirDolu : Tema.SatirBos; it.ForeColor = Tema.Metin;
                        it.Tag = d ? null : a;
                        lv.Items.Add(it);
                    }
                    lv.EndUpdate();
                };
                cb.CheckedChanged += (o, e) => doldur();
                doldur();
                IPAddress secilen = null;
                var btnKullan = new Button { Text = Dil.T("Bu adresi kullan", "Use this address", "Adresse verwenden"), Location = new Point(526, 512), Size = new Size(128, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Right, BackColor = Mavi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Tag = "sabit", Font = new Font("Segoe UI Semibold", 9.5f) };
                btnKullan.FlatAppearance.BorderSize = 0;
                var btnKapatL = new Button { Text = Dil.T("Kapat", "Close", "Schließen"), DialogResult = DialogResult.Cancel, Location = new Point(660, 512), Size = new Size(88, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Right, FlatStyle = FlatStyle.System };
                Action sec = () =>
                {
                    if (lv.SelectedItems.Count == 0) return;
                    var a = lv.SelectedItems[0].Tag as IPAddress;
                    if (a == null) { MessageBox.Show(f, Dil.T("Bu adres kullanımda. Lütfen yeşil (boş) bir adres seçin.", "This address is in use. Please choose a green (free) address.", "Diese Adresse ist belegt. Bitte eine grüne (freie) Adresse wählen."), "Technoscope IP Setup", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                    secilen = a; f.DialogResult = DialogResult.OK; f.Close();
                };
                btnKullan.Click += (o, e) => sec();
                var btnExcel = new Button { Text = Dil.T("Excel'e aktar", "Export to Excel", "Excel-Export"), Location = new Point(12, 512), Size = new Size(118, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, FlatStyle = FlatStyle.System };
                btnExcel.Click += (o, e) => ExceleAktar(f, cb.Checked);
                f.Controls.Add(btnExcel);
                lv.DoubleClick += (o, e) => sec();
                f.Controls.Add(btnKullan); f.Controls.Add(btnKapatL);
                f.CancelButton = btnKapatL;
                if (f.ShowDialog(this) == DialogResult.OK && secilen != null)
                {
                    if (rbDhcp.Checked) rbStatik.Checked = true;
                    doldururken = true; txtIp.Text = secilen.ToString(); doldururken = false;
                    Musait(Dil.T("✓ Seçilen adres: ", "✓ Selected address: ", "✓ Gewählte Adresse: ") + secilen + Dil.T(" (tarama sonucuna göre boş).", " (free according to the scan).", " (laut Scan frei)."), Yesil);
                }
            }
        }

        // ================= Sık kullanılanlar / son 3 =================
        void AyarlariYukle()
        {
            ayarlar.Clear();
            try
            {
                if (File.Exists(AyarDosyasi))
                    foreach (var s in File.ReadAllLines(AyarDosyasi, Encoding.UTF8))
                    {
                        if (s.StartsWith("AYAR|dil|") || s.StartsWith("AYAR|tema|")) continue;
                        if (s.StartsWith("AYAR|davranis|"))
                        {
                            int d;
                            if (int.TryParse(s.Substring(14), out d) && d >= 0 && d <= 2) { doldururken = true; cmbDavranis.SelectedIndex = d; doldururken = false; }
                            continue;
                        }
                        var a = Ayar.Oku(s);
                        if (a != null) ayarlar.Add(a);
                    }
            }
            catch { }
            HizliListeyiDoldur();
        }

        void AyarlariKaydet()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AyarDosyasi));
                File.WriteAllLines(AyarDosyasi, new[] { "AYAR|dil|" + Dil.Kodlar[Dil.K], Tema.AyarSatiri(), "AYAR|davranis|" + cmbDavranis.SelectedIndex }.Concat(ayarlar.Select(a => a.Satir())), Encoding.UTF8);
            }
            catch { }
        }

        void HizliListeyiDoldur()
        {
            doldururken = true;
            cmbHizli.Items.Clear();
            cmbHizli.Items.Add(ayarlar.Count == 0 ? Dil.T("(henüz kayıt yok)", "(nothing saved yet)", "(noch nichts gespeichert)") : Dil.T("Bir ayar seçin...", "Choose a setting...", "Einstellung wählen..."));
            foreach (var a in ayarlar.Where(x => x.Favori)) cmbHizli.Items.Add(a);
            foreach (var a in ayarlar.Where(x => !x.Favori)) cmbHizli.Items.Add(a);
            cmbHizli.SelectedIndex = 0;
            doldururken = false;
        }

        void HizliSec()
        {
            if (doldururken) return;
            var a = cmbHizli.SelectedItem as Ayar;
            if (a == null) return;
            doldururken = true;
            rbStatik.Checked = a.Mod == "S"; rbApipa.Checked = a.Mod == "A"; rbDhcp.Checked = a.Mod == "D";
            txtIp.Text = a.Ip; MaskSec(a.Mask); txtGw.Text = a.Gw;
            doldururken = false;
            if (a.Mod == "S") AlanlariAc(true, true, true);
            else if (a.Mod == "A") AlanlariAc(true, false, false);
            else AlanlariAc(false, false, false);
            Musait("", Metin);
        }

        Ayar FormdakiAyar()
        {
            string mod = rbDhcp.Checked ? "D" : rbApipa.Checked ? "A" : "S";
            return new Ayar
            {
                Mod = mod,
                Ip = mod == "D" ? "" : txtIp.Text.Trim(),
                Mask = mod == "D" ? "" : MaskMetni(),
                Gw = mod == "S" ? txtGw.Text.Trim() : ""
            };
        }

        void FavoriEkle()
        {
            var a = FormdakiAyar();
            string ad = IsimSor(a.Mod == "D" ? Dil.T("Otomatik IP", "Automatic IP", "Automatische IP") : a.Ip);
            if (ad == null) return;
            a.Favori = true; a.Ad = ad;
            ayarlar.RemoveAll(x => x.Favori && x.AyniMi(a));
            ayarlar.Insert(0, a);
            AyarlariKaydet(); HizliListeyiDoldur();
            lblDurum.ForeColor = Yesil; lblDurum.Text = "★ \"" + ad + Dil.T("\" sık kullanılanlara eklendi.", "\" added to favourites.", "\" zu Favoriten hinzugefügt.");
        }

        void AyarSil()
        {
            var a = cmbHizli.SelectedItem as Ayar;
            if (a == null) return;
            ayarlar.Remove(a);
            AyarlariKaydet(); HizliListeyiDoldur();
        }

        void SonKullanilanaEkle(Ayar a)
        {
            ayarlar.RemoveAll(x => !x.Favori && x.AyniMi(a));
            int ilkSon = ayarlar.FindIndex(x => !x.Favori);
            ayarlar.Insert(ilkSon < 0 ? ayarlar.Count : ilkSon, a);
            var sonlar = ayarlar.Where(x => !x.Favori).ToList();
            foreach (var fazla in sonlar.Skip(3)) ayarlar.Remove(fazla);
            AyarlariKaydet(); HizliListeyiDoldur();
        }

        string IsimSor(string varsayilan)
        {
            using (var f = new Form { Text = Dil.T("Sık kullanılanlara ekle", "Add to favourites", "Zu Favoriten hinzufügen"), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(360, 120), MaximizeBox = false, MinimizeBox = false, Font = Font })
            {
                f.Load += (o, e) => Tema.Uygula(f);
                f.Controls.Add(new Label { Text = Dil.T("Bu ayara bir isim verin (örn. \"Stüdyo Dante\"):", "Give this setting a name (e.g. \"Studio Dante\"):", "Name für diese Einstellung (z. B. \"Studio Dante\"):"), Location = new Point(12, 12), AutoSize = true });
                var t = new TextBox { Text = varsayilan, Location = new Point(12, 38), Size = new Size(336, 26) };
                var ok = new Button { Text = Dil.T("Kaydet", "Save", "Speichern"), DialogResult = DialogResult.OK, Location = new Point(176, 78), Size = new Size(84, 30) };
                var ip = new Button { Text = Dil.T("Vazgeç", "Cancel", "Abbrechen"), DialogResult = DialogResult.Cancel, Location = new Point(264, 78), Size = new Size(84, 30) };
                f.Controls.AddRange(new Control[] { t, ok, ip });
                f.AcceptButton = ok; f.CancelButton = ip;
                return f.ShowDialog(this) == DialogResult.OK && t.Text.Trim() != "" ? t.Text.Trim() : null;
            }
        }

        // ================= Ek IP =================
        async Task EkIpEkle()
        {
            var n = SeciliKart();
            if (n == null) { Hata(Dil.T("Önce bir ağ kartı seçin.", "Choose a network card first.", "Bitte zuerst eine Netzwerkkarte wählen.")); return; }
            bool dhcp = false;
            try { dhcp = n.GetIPProperties().GetIPv4Properties().IsDhcpEnabled; } catch { }
            if (dhcp)
            {
                MessageBox.Show(this, Dil.T("Ek IP ekleyebilmek için kartın ana adresi statik olmalı.\n\nÖnce \"Statik IP ver\" ile ana adresi verin, sonra ek IP ekleyin.", "To add an extra IP, the card's main address must be static.\n\nFirst set the main address with \"Set static IP\", then add the extra IP.", "Für eine zusätzliche IP muss die Hauptadresse statisch sein.\n\nZuerst mit \"Statische IP setzen\" die Hauptadresse setzen, dann die zusätzliche IP hinzufügen."),
                    "Technoscope IP Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            IPAddress anaIp, anaMask;
            KartAdresi(n, out anaIp, out anaMask);
            string oneriIp = anaIp != null && anaIp.ToString().StartsWith("169.254.") ? "192.168.1.20" : "169.254.100.20";
            string oneriMask = oneriIp.StartsWith("169.254.") ? "255.255.0.0" : "255.255.255.0";

            string ipS = null, maskS = null;
            using (var f = new Form { Text = Dil.T("Ek IP ekle", "Add extra IP", "Zusätzliche IP hinzufügen"), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(420, 170), MaximizeBox = false, MinimizeBox = false, Font = Font, Icon = Icon })
            {
                f.Load += (o, e) => Tema.Uygula(f);
                f.Controls.Add(new Label { Text = Dil.T("Kart, ana adresine ek olarak bu adresi de kullanacak.\nÖrnek: Dante için 169.254 + kontrol ağı birlikte.", "The card will use this address in addition to its main address.\nExample: Dante 169.254 + control network together.", "Die Karte nutzt diese Adresse zusätzlich zur Hauptadresse.\nBeispiel: Dante 169.254 + Steuernetz gleichzeitig."), Location = new Point(12, 10), Size = new Size(396, 36) });
                f.Controls.Add(new Label { Text = Dil.T("IP adresi", "IP address", "IP-Adresse"), Location = new Point(12, 59), AutoSize = true });
                var tIp = new TextBox { Text = oneriIp, Location = new Point(110, 56), Size = new Size(150, 26) };
                f.Controls.Add(new Label { Text = Dil.T("Subnet mask", "Subnet mask", "Subnetzmaske"), Location = new Point(12, 93), AutoSize = true });
                var cM = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(110, 90), Size = new Size(298, 26) };
                foreach (int pr in new[] { 8, 16, 20, 22, 23, 24, 25, 26, 27, 28, 29, 30 }) cM.Items.Add(new MaskItem(pr));
                foreach (MaskItem it in cM.Items) if (it.Mask == oneriMask) cM.SelectedItem = it;
                var ok = new Button { Text = Dil.T("Ekle", "Add", "Hinzufügen"), DialogResult = DialogResult.OK, Location = new Point(230, 128), Size = new Size(86, 32) };
                var ip = new Button { Text = Dil.T("Vazgeç", "Cancel", "Abbrechen"), DialogResult = DialogResult.Cancel, Location = new Point(322, 128), Size = new Size(86, 32) };
                f.Controls.AddRange(new Control[] { tIp, cM, ok, ip });
                f.AcceptButton = ok; f.CancelButton = ip;
                if (f.ShowDialog(this) != DialogResult.OK) return;
                ipS = tIp.Text.Trim();
                maskS = cM.SelectedItem is MaskItem ? ((MaskItem)cM.SelectedItem).Mask : "";
            }
            IPAddress a, m;
            if (!Ipv4Mu(ipS, out a)) { Hata(Dil.T("Ek IP adresi geçersiz.", "Extra IP address is invalid.", "Zusätzliche IP ist ungültig.")); return; }
            if (!Ipv4Mu(maskS, out m) || !MaskGecerli(m)) { Hata(Dil.T("Subnet mask geçersiz.", "Subnet mask is invalid.", "Subnetzmaske ist ungültig.")); return; }
            await NetshCalistirVeYenile("interface ipv4 add address name=\"" + n.Name + "\" " + a + " " + m, Dil.T("Ek IP eklendi: ", "Extra IP added: ", "Zusätzliche IP hinzugefügt: ") + a);
        }

        async Task EkIpSil()
        {
            var n = SeciliKart();
            var s = lstEk.SelectedItem as string;
            if (n == null || s == null || s.StartsWith("(")) { Hata(Dil.T("Kaldırmak için listeden bir ek IP seçin.", "Select an extra IP in the list to remove it.", "Zum Entfernen eine IP in der Liste wählen.")); return; }
            string ip = s.Split(new[] { ' ' })[0];
            await NetshCalistirVeYenile("interface ipv4 delete address name=\"" + n.Name + "\" addr=" + ip, Dil.T("Ek IP kaldırıldı: ", "Extra IP removed: ", "Zusätzliche IP entfernt: ") + ip);
        }

        async Task NetshCalistirVeYenile(string komut, string basariMesaji)
        {
            btnEkEkle.Enabled = btnEkSil.Enabled = btnUygula.Enabled = false;
            lblDurum.ForeColor = Metin; lblDurum.Text = Dil.T("Uygulanıyor, lütfen bekleyin...", "Applying, please wait...", "Wird übernommen, bitte warten...");
            var sb = new StringBuilder();
            int kod = await Task.Run(() => { int k = Calistir("netsh", komut, sb); System.Threading.Thread.Sleep(2500); return k; });
            btnEkEkle.Enabled = btnEkSil.Enabled = btnUygula.Enabled = true;
            KartlariYukle(false);
            if (kod == 0) { lblDurum.ForeColor = Yesil; lblDurum.Text = basariMesaji; }
            else Hata(Dil.T("İşlem yapılamadı.\n", "Operation failed.\n", "Vorgang fehlgeschlagen.\n") + sb.ToString().Trim());
        }

        // ================= Uygula =================
        async Task Uygula()
        {
            var n = SeciliKart();
            if (n == null) { Hata(Dil.T("Önce bir ağ kartı seçin.", "Choose a network card first.", "Bitte zuerst eine Netzwerkkarte wählen.")); return; }
            string ad = n.Name;
            string komut1, komut2 = null;
            IPAddress ip = null, mask = null, gw = null;
            bool dhcp = rbDhcp.Checked;

            if (dhcp)
            {
                komut1 = "interface ipv4 set address name=\"" + ad + "\" source=dhcp";
                komut2 = "interface ipv4 set dnsservers name=\"" + ad + "\" source=dhcp";
            }
            else
            {
                if (!Ipv4Mu(txtIp.Text, out ip)) { Hata(Dil.T("IP adresi geçersiz. Örnek: 192.168.1.20", "Invalid IP address. Example: 192.168.1.20", "Ungültige IP-Adresse. Beispiel: 192.168.1.20")); return; }
                if (rbApipa.Checked)
                {
                    var b = ip.GetAddressBytes();
                    if (b[0] != 169 || b[1] != 254 || b[2] == 0 || b[2] == 255) { Hata(Dil.T("Dante 169.254 modunda adres 169.254.1.1 ile 169.254.254.254 arasında olmalı.", "In Dante 169.254 mode the address must be between 169.254.1.1 and 169.254.254.254.", "Im Dante-169.254-Modus muss die Adresse zwischen 169.254.1.1 und 169.254.254.254 liegen.")); return; }
                    mask = IPAddress.Parse("255.255.0.0");
                }
                else
                {
                    if (!Ipv4Mu(MaskMetni(), out mask) || !MaskGecerli(mask)) { Hata(Dil.T("Bir subnet mask seçin.", "Choose a subnet mask.", "Bitte Subnetzmaske wählen.")); return; }
                    if (txtGw.Text.Trim() != "" && !Ipv4Mu(txtGw.Text, out gw)) { Hata(Dil.T("Gateway geçersiz. Boş bırakabilirsiniz.", "Invalid gateway. You can leave it empty.", "Ungültiges Gateway. Sie können es leer lassen.")); return; }
                }

                // Aynı ağdaysak, adres başka bir cihazda mı diye son bir kontrol
                IPAddress kartIp;
                if (AgKontrol(ip, out kartIp) == null && !ip.Equals(kartIp))
                {
                    lblDurum.ForeColor = Metin; lblDurum.Text = Dil.T("Adres kontrol ediliyor...", "Checking address...", "Adresse wird geprüft...");
                    string mac = await Task.Run(() => Sorgula(ip));
                    if (mac != null && MessageBox.Show(ip + Dil.T(" adresi şu an başka bir cihazda (cihaz kimliği ", " is currently used by another device (device ID ", " wird gerade von einem anderen Gerät verwendet (Geräte-ID ") + mac + ").\n\n" +
                        Dil.T("Aynı adresi vermek çakışmaya yol açar. Yine de verilsin mi?\n\n(Önerilen: \"Boş adres bul\" düğmesini kullanın.)", "Using the same address causes a conflict. Set it anyway?\n\n(Recommended: use the \"Find free IP\" button.)", "Dieselbe Adresse führt zu einem Konflikt. Trotzdem setzen?\n\n(Empfohlen: Schaltfläche \"Freie IP finden\" verwenden.)"),
                        "Technoscope IP Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    { lblDurum.Text = ""; return; }
                }
                komut1 = "interface ipv4 set address name=\"" + ad + "\" static " + ip + " " + mask + (gw != null ? " " + gw : "");
            }

            var kayit = FormdakiAyar();
            btnUygula.Enabled = false;
            lblDurum.ForeColor = Metin;
            lblDurum.Text = Dil.T("Uygulanıyor, lütfen bekleyin...", "Applying, please wait...", "Wird übernommen, bitte warten...");
            string cikti = await Task.Run(() =>
            {
                var sb = new StringBuilder();
                int kod = Calistir("netsh", komut1, sb);
                if (komut2 != null) Calistir("netsh", komut2, sb);
                if (dhcp) Calistir("ipconfig", "/renew \"" + ad + "\"", null);
                System.Threading.Thread.Sleep(3000);
                return (kod == 0 ? "OK" : "HATA") + "|" + sb.ToString();
            });
            btnUygula.Enabled = true;
            KartlariYukle(false);
            if (cikti.StartsWith("OK"))
            {
                lblDurum.ForeColor = Yesil;
                lblDurum.Text = dhcp ? Dil.T("Tamam. Kart otomatik IP'de (DHCP).", "Done. The card is on automatic IP (DHCP).", "Fertig. Die Karte nutzt automatische IP (DHCP).") : Dil.T("Tamam. Yeni adres: ", "Done. New address: ", "Fertig. Neue Adresse: ") + ip;
                SonKullanilanaEkle(kayit);
            }
            else
            {
                string msg = cikti.Substring(cikti.IndexOf('|') + 1).Trim();
                Hata(Dil.T("Adres verilemedi.", "Could not set the address.", "Adresse konnte nicht gesetzt werden.") + (msg != "" ? "\n" + msg : ""));
            }
        }

        internal static int Calistir(string exe, string args, StringBuilder sb)
        {
            try
            {
                var psi = new ProcessStartInfo(exe, args)
                {
                    UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.GetEncoding(857)
                };
                using (var p = Process.Start(psi))
                {
                    string o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
                    p.WaitForExit(30000);
                    if (sb != null) sb.AppendLine(o.Trim());
                    return p.ExitCode;
                }
            }
            catch (Exception ex) { if (sb != null) sb.AppendLine(ex.Message); return -1; }
        }

        // ================= Sosyal medya ve iletişim =================
        const string YouTubeAdres = "https://www.youtube.com/@Technoscope_Tv";
        const string InstagramAdres = "https://www.instagram.com/technoscope_tv/";
        const string FacebookAdres = "https://www.facebook.com/profile.php?id=61595733611951";
        const string GitHubAdres = "https://github.com/Technoscope-Tv/ip-setup";
        const string MailAdres = "teknoskop.tv@gmail.com";

        // Program yönetici olarak çalıştığı için bağlantıları Explorer üzerinden açıyoruz;
        // böylece tarayıcı normal kullanıcı olarak açılır.
        internal static void Ac(string adres)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + adres + "\"") { UseShellExecute = true }); }
            catch
            {
                try { Process.Start(new ProcessStartInfo(adres) { UseShellExecute = true }); } catch { }
            }
        }

        static Bitmap Simge(int tur)
        {
            int s = 26;
            var b = new Bitmap(s, s);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                if (tur == 0) // YouTube: kırmızı yuvarlatılmış kutu, beyaz üçgen
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 5, s - 2, s - 10), 6)) g.FillPath(new SolidBrush(Color.FromArgb(255, 0, 0)), yol);
                    g.FillPolygon(Brushes.White, new[] { new PointF(10.5f, 9), new PointF(10.5f, 17), new PointF(17.5f, 13) });
                }
                else if (tur == 1) // Instagram: renkli kare, beyaz çerçeve ve daire
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 1, s - 2, s - 2), 7))
                    using (var fr = new System.Drawing.Drawing2D.LinearGradientBrush(new Point(0, s), new Point(s, 0), Color.FromArgb(254, 218, 117), Color.FromArgb(150, 47, 191)))
                    {
                        var cb = new System.Drawing.Drawing2D.ColorBlend
                        {
                            Colors = new[] { Color.FromArgb(254, 218, 117), Color.FromArgb(250, 126, 30), Color.FromArgb(214, 41, 118), Color.FromArgb(150, 47, 191) },
                            Positions = new[] { 0f, 0.3f, 0.6f, 1f }
                        };
                        fr.InterpolationColors = cb;
                        g.FillPath(fr, yol);
                    }
                    using (var pen = new Pen(Color.White, 2f))
                    {
                        using (var yol = Yuvarlak(new Rectangle(6, 6, 14, 14), 4)) g.DrawPath(pen, yol);
                        g.DrawEllipse(pen, 9.5f, 9.5f, 7, 7);
                    }
                    g.FillEllipse(Brushes.White, 16.5f, 7.5f, 2.2f, 2.2f);
                }
                else // Facebook: mavi daire, beyaz f
                {
                    g.FillEllipse(new SolidBrush(Color.FromArgb(24, 119, 242)), 1, 1, s - 2, s - 2);
                    using (var f = new Font("Arial", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("f", f, Brushes.White, new RectangleF(1, 3, s, s), sf);
                    }
                }
            }
            return b;
        }

        static System.Drawing.Drawing2D.GraphicsPath Yuvarlak(Rectangle r, int y)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            int d = y * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        void SosyalEkle(Panel header)
        {
            var ipucu = new ToolTip();
            var liste = new[]
            {
                new { Tur = 0, Adres = YouTubeAdres, Yazi = Dil.T("YouTube'da abone ol", "Subscribe on YouTube", "Auf YouTube abonnieren") },
                new { Tur = 1, Adres = InstagramAdres, Yazi = Dil.T("Instagram'da takip et", "Follow on Instagram", "Auf Instagram folgen") },
                new { Tur = 2, Adres = FacebookAdres, Yazi = Dil.T("Facebook'ta takip et", "Follow on Facebook", "Auf Facebook folgen") },
            };
            int x = 450;
            foreach (var s in liste)
            {
                var pb = new PictureBox { Image = Simge(s.Tur), Location = new Point(x, 44), Size = new Size(26, 26), Cursor = Cursors.Hand, BackColor = Koyu };
                string adres = s.Adres;
                pb.Click += (o, e) => Ac(adres);
                ipucu.SetToolTip(pb, s.Yazi);
                header.Controls.Add(pb);
                x += 34;
            }

            var lnkMail = new LinkLabel { Text = Dil.T("İletişim", "Contact", "Kontakt"), AutoSize = true, Location = new Point(450, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkMail.LinkClicked += (o, e) => MailAc();
            ipucu.SetToolTip(lnkMail, MailAdres);
            header.Controls.Add(lnkMail);
            var lnkGit = new LinkLabel { Text = "GitHub", AutoSize = true, Location = new Point(504, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkGit.LinkClicked += (o, e) => Ac(GitHubAdres);
            ipucu.SetToolTip(lnkGit, Dil.T("Yeni sürümler", "New versions", "Neue Versionen"));
            header.Controls.Add(lnkGit);
            // "İletişim" yazısının uzunluğu dile göre değişir; GitHub'ı hemen yanına yerleştir
            lnkGit.Left = lnkMail.Right + 4;
        }

        void MailAc()
        {
            string surum = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            string konu = Dil.T("Technoscope IP Setup – Soru / Öneri", "Technoscope IP Setup – Question / Feedback", "Technoscope IP Setup – Frage / Feedback");
            string govde = Dil.T("Merhaba,\n\n\n\n", "Hello,\n\n\n\n", "Hallo,\n\n\n\n") +
                           "---\n" + Dil.T("Program sürümü: ", "Program version: ", "Programmversion: ") + surum +
                           "\nWindows: " + Environment.OSVersion.Version;
            try { Clipboard.SetText(MailAdres); } catch { }
            Ac("mailto:" + MailAdres + "?subject=" + Uri.EscapeDataString(konu) + "&body=" + Uri.EscapeDataString(govde.Replace("\n", "\r\n")));
            lblDurum.ForeColor = Metin;
            lblDurum.Text = Dil.T("Mail adresi kopyalandı: ", "Email address copied: ", "E-Mail-Adresse kopiert: ") + MailAdres;
        }

        void Hata(string m)
        {
            lblDurum.ForeColor = Kirmizi;
            lblDurum.Text = m.Split(new[] { '\n' })[0];
            if (m.Contains("\n")) MessageBox.Show(m, "Technoscope IP Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
