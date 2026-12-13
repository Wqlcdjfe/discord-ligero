using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace Ligero;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var relevo = args.Contains("--relevo");
        EventWaitHandle aviso;
        bool primera;
        var vueltas = 0;
        while (true)
        {
            aviso = new EventWaitHandle(false, EventResetMode.AutoReset, "DiscordLigero.Abrir", out primera);
            if (primera || !relevo || vueltas++ >= 50) break;
            aviso.Dispose();
            Thread.Sleep(100);
        }
        using (aviso)
        {
            if (!primera)
            {
                aviso.Set();
                return;
            }
            ApplicationConfiguration.Initialize();
            Application.Run(new Ventana(aviso, args.Contains("--oculto")));
        }
    }
}

sealed class Ventana : Form
{
    const string Inicio = "https://discord.com/app";
    const string Arranque = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Nombre = "DiscordLigero";

    static readonly string Datos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Nombre);
    static readonly string Sitio = Path.Combine(Datos, "ventana.txt");
    static readonly string Extras = Path.Combine(Datos, "plugins");
    static readonly string Apagados = Path.Combine(Extras, "apagados.txt");
    static readonly string Escala = Path.Combine(Datos, "zoom.txt");
    static readonly string Estreno = Path.Combine(Datos, "inicio.txt");
    static readonly string Almacen = Path.Combine(Datos, "tienda");
    static readonly string Ajuste = Path.Combine(Datos, "vencord.txt");
    static readonly string Taller = Path.Combine(Datos, "vencord");
    const string Paquete = "https://github.com/Vendicated/Vencord/releases/download/devbuild/extension-chrome.zip";
    const string Ficha = "https://api.github.com/repos/Vendicated/Vencord/releases/tags/devbuild";
    const string Mod = "Vencord Web";

    readonly WebView2 web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(30, 31, 34) };
    readonly NotifyIcon bandeja = new() { Text = "Discord", Icon = SystemIcons.Application, Visible = true };
    readonly System.Windows.Forms.Timer reloj = new() { Interval = 15000 };
    readonly System.Windows.Forms.Timer vigia = new() { Interval = 700 };
    static readonly HttpClient red = new() { Timeout = TimeSpan.FromSeconds(25) };
    static readonly System.Text.RegularExpressions.Regex Importa = new("@import\\s*(?:url\\(\\s*(?:\"([^\"]*)\"|\x27([^\x27]*)\x27|([^)\\s]*))\\s*\\)|\"([^\"]*)\"|\x27([^\x27]*)\x27)[^;]*;", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    static readonly System.Text.RegularExpressions.Regex Enlace = new("url\\(\\s*([\"\x27]?)([^\"\x27)]+)\\1\\s*\\)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    static readonly System.Text.RegularExpressions.Regex Letra = new("@font-face\\s*\\{[^}]*\\}", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    static readonly System.Text.RegularExpressions.Regex Relleno = new(@"/\*.*?\*/|url\([^)]*\)", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);
    static readonly System.Text.RegularExpressions.Regex Clase = new(@"\.([A-Za-z][A-Za-z0-9]*(?:_{1,2}[A-Za-z0-9_-]{5,}|-(?=[a-z_-]*[A-Z0-9])[A-Za-z0-9_-]{6}(?![A-Za-z0-9_-])))");
    static readonly Dictionary<string, string> Figuras = new()
    {
        [".png"] = "image/png",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".gif"] = "image/gif",
        [".webp"] = "image/webp",
        [".svg"] = "image/svg+xml",
        [".avif"] = "image/avif"
    };
    static readonly string[] Ajenos = [".woff", ".woff2", ".ttf", ".otf", ".eot", ".css"];
    static readonly string[] Abiertos = ["discord.com", "discordapp.com", "discordapp.net", "i.imgur.com"];
    readonly SemaphoreSlim turno = new(1, 1);
    readonly SemaphoreSlim cerrojo = new(1, 1);
    bool ampliable;
    bool encendido;
    bool? cargado;
    string fase = "";
    readonly List<string> puestos = [];
    readonly List<string> temas = [];
    readonly Dictionary<int, string[]> clases = [];
    readonly Dictionary<int, bool> aptos = [];
    List<JsonElement>? tienda;
    Task? revision;
    readonly ToolStripMenuItem extras = new("Plugins y temas");
    readonly bool oculto;
    Icon? propio;
    Bitmap? lienzo;
    Icon? marcado;
    string cuenta = "";
    int tono = -1;
    bool fijo;
    bool salir;
    bool llena;
    FormWindowState previo;
    Rectangle anterior;

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr ventana, int atributo, ref int valor, int largo);

    [DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr icono);

    [DllImport("user32.dll")]
    static extern bool IsZoomed(IntPtr ventana);

    delegate bool Recorrido(IntPtr ventana, IntPtr dato);

    [DllImport("user32.dll")]
    static extern bool EnumWindows(Recorrido paso, IntPtr dato);

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr ventana, out uint proceso);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr ventana);

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr ventana, out Marco marco);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetWindowText(IntPtr ventana, System.Text.StringBuilder texto, int largo);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetClassName(IntPtr ventana, System.Text.StringBuilder nombre, int largo);

    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr ventana, int modo);

    [DllImport("user32.dll")]
    static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    static extern bool PostMessage(IntPtr ventana, int mensaje, IntPtr w, IntPtr l);

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int tecla);

    [DllImport("shell32.dll")]
    static extern IntPtr SHAppBarMessage(uint orden, ref Barra datos);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern uint PrivateExtractIcons(string archivo, int indice, int ancho, int alto, IntPtr[] iconos, uint[]? ids, uint cuantos, uint opciones);

    [StructLayout(LayoutKind.Sequential)]
    struct Marco
    {
        public int Izquierda, Arriba, Derecha, Abajo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Barra
    {
        public int Largo;
        public IntPtr Ventana;
        public uint Aviso;
        public uint Lado;
        public Marco Zona;
        public IntPtr Dato;
    }

    public Ventana(EventWaitHandle aviso, bool oculto)
    {
        this.oculto = oculto;
        Text = "Discord";
        Icon = SystemIcons.Application;
        BackColor = Color.FromArgb(30, 31, 34);
        var area = Screen.PrimaryScreen!.WorkingArea;
        var factor = DeviceDpi / 96f;
        MinimumSize = new Size(Math.Min((int)(940 * factor), area.Width), Math.Min((int)(500 * factor), area.Height));
        Size = new Size(Math.Min((int)(1280 * factor), area.Width), Math.Min((int)(780 * factor), area.Height));
        StartPosition = FormStartPosition.CenterScreen;
        if (oculto) Opacity = 0;
        Colocar();
        Controls.Add(web);
        Oficial();

        var abrir = new ToolStripMenuItem("Abrir", null, (_, _) => Mostrar());
        Estrenar();
        Reparar();
        var inicio = new ToolStripMenuItem("Abrir con Windows") { CheckOnClick = true, Checked = ConWindows() };
        inicio.CheckedChanged += (_, _) => ConWindows(inicio.Checked);
        var recargar = new ToolStripMenuItem("Recargar", null, (_, _) => Nucleo()?.Reload());
        var cerrar = new ToolStripMenuItem("Salir", null, (_, _) => { salir = true; Close(); });
        bandeja.ContextMenuStrip = new ContextMenuStrip();
        bandeja.ContextMenuStrip.Items.AddRange([abrir, recargar, extras, inicio, new ToolStripSeparator(), cerrar]);
        bandeja.ContextMenuStrip.Opening += (_, _) => Listar();
        Listar();
        bandeja.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Mostrar(); };

        new Thread(() =>
        {
            while (aviso.WaitOne())
                if (IsHandleCreated) BeginInvoke(Mostrar);
        }) { IsBackground = true }.Start();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        var oscuro = 1;
        DwmSetWindowAttribute(Handle, 20, ref oscuro, sizeof(int));
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x83 && m.WParam != IntPtr.Zero)
        {
            var antes = Marshal.PtrToStructure<Marco>(m.LParam);
            base.WndProc(ref m);
            var zona = Marshal.PtrToStructure<Marco>(m.LParam);
            var maxima = IsZoomed(Handle);
            zona.Arriba = antes.Arriba + (maxima ? zona.Izquierda - antes.Izquierda : 0);
            if (maxima) Asomar(ref zona, antes);
            Marshal.StructureToPtr(zona, m.LParam, false);
            m.Result = IntPtr.Zero;
            return;
        }
        base.WndProc(ref m);
    }

    static bool Escondida(uint lado, Rectangle pantalla)
    {
        var barra = new Barra
        {
            Largo = Marshal.SizeOf<Barra>(),
            Lado = lado,
            Zona = new Marco { Izquierda = pantalla.Left, Arriba = pantalla.Top, Derecha = pantalla.Right, Abajo = pantalla.Bottom }
        };
        return SHAppBarMessage(11, ref barra) != IntPtr.Zero;
    }

    static void Asomar(ref Marco zona, Marco antes)
    {
        var pantalla = Screen.FromRectangle(Rectangle.FromLTRB(antes.Izquierda, antes.Arriba, antes.Derecha, antes.Abajo)).Bounds;
        if (Escondida(0, pantalla)) zona.Izquierda += 2;
        if (Escondida(1, pantalla)) zona.Arriba += 2;
        if (Escondida(2, pantalla)) zona.Derecha -= 2;
        if (Escondida(3, pantalla)) zona.Abajo -= 2;
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            await Iniciar();
        }
        catch (Exception error)
        {
            MessageBox.Show("No se pudo iniciar WebView2. Instala o repara Microsoft Edge WebView2 Runtime.\n\n" + error.Message, "Discord", MessageBoxButtons.OK, MessageBoxIcon.Error);
            salir = true;
            Close();
        }
    }

    async Task Iniciar()
    {
        Directory.CreateDirectory(Datos);
        encendido = ampliable = Apuntes()[0] == "1";
        var entorno = await CoreWebView2Environment.CreateAsync(null, Datos,
            new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required") { AreBrowserExtensionsEnabled = ampliable, EnableTrackingPrevention = false });
        await web.EnsureCoreWebView2Async(entorno);
        var nucleo = web.CoreWebView2;
        web.ZoomFactor = File.Exists(Escala) && double.TryParse(File.ReadAllText(Escala), System.Globalization.CultureInfo.InvariantCulture, out var guardada) ? Math.Clamp(guardada, 0.5, 1.5) : 1.2;
        Minimo();
        web.ZoomFactorChanged += (_, _) =>
        {
            if (web.ZoomFactor > 1.5)
            {
                web.ZoomFactor = 1.5;
                return;
            }
            Minimo();
            try
            {
                File.WriteAllText(Escala, web.ZoomFactor.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
            catch (Exception)
            {
            }
        };
        nucleo.Settings.IsStatusBarEnabled = false;
        nucleo.Settings.AreDevToolsEnabled = false;
        nucleo.Settings.IsSwipeNavigationEnabled = false;
        nucleo.Settings.IsGeneralAutofillEnabled = false;
        nucleo.Settings.IsNonClientRegionSupportEnabled = true;
        await nucleo.AddScriptToExecuteOnDocumentCreatedAsync(Recurso("barra.js"));
        nucleo.WebMessageReceived += async (_, a) => await Orden(a.TryGetWebMessageAsString());
        nucleo.DocumentTitleChanged += (_, _) => Titulo(nucleo.DocumentTitle);
        nucleo.FaviconChanged += async (_, _) => await Icono(nucleo);
        nucleo.PermissionRequested += Permiso;
        nucleo.NewWindowRequested += (_, a) =>
        {
            if (string.IsNullOrEmpty(a.Uri) || a.Uri == "about:blank") return;
            a.Handled = true;
            Process.Start(new ProcessStartInfo(a.Uri) { UseShellExecute = true });
        };
        nucleo.ContainsFullScreenElementChanged += (_, _) => Llenar(nucleo.ContainsFullScreenElement);
        nucleo.ProcessFailed += (_, a) => Caida(nucleo, a.ProcessFailedKind);
        var intentos = 0;
        nucleo.NavigationCompleted += async (_, a) =>
        {
            if (!a.IsSuccess && a.WebErrorStatus is not (CoreWebView2WebErrorStatus.OperationCanceled or CoreWebView2WebErrorStatus.ConnectionAborted))
            {
                await Task.Delay(Math.Min(30000, 2000 << Math.Min(intentos++, 4)));
                if (!IsDisposed) nucleo.Navigate(Inicio);
                return;
            }
            intentos = 0;
            _ = Verificar(nucleo);
            await Task.Delay(4000);
            await Tono();
        };
        reloj.Tick += async (_, _) => await Tono();
        reloj.Start();
        vigia.Tick += (_, _) => Aviso();
        vigia.Start();
        await Cargar();
        await Preparar();
        nucleo.Navigate(Inicio);
        Ahorrar(!Visible || WindowState == FormWindowState.Minimized);
        _ = Renovar();
    }

    void Caida(CoreWebView2 nucleo, CoreWebView2ProcessFailedKind tipo)
    {
        if (tipo == CoreWebView2ProcessFailedKind.BrowserProcessExited)
        {
            if (salir) return;
            reloj.Stop();
            Guardar();
            Relevar();
            return;
        }
        if (tipo is CoreWebView2ProcessFailedKind.RenderProcessExited or CoreWebView2ProcessFailedKind.RenderProcessUnresponsive)
            BeginInvoke(() => nucleo.Reload());
    }

    void Relevar()
    {
        Process.Start(new ProcessStartInfo(Environment.ProcessPath!, Visible ? "--relevo" : "--relevo --oculto") { UseShellExecute = false });
        salir = true;
        Close();
    }

    async Task Relanzar()
    {
        await Task.Yield();
        if (salir) return;
        salir = true;
        reloj.Stop();
        Guardar();
        Process? motor = null;
        try
        {
            motor = Process.GetProcessById((int)web.CoreWebView2.BrowserProcessId);
        }
        catch (Exception)
        {
        }
        web.Dispose();
        if (motor is not null)
        {
            using var plazo = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            try
            {
                await motor.WaitForExitAsync(plazo.Token);
            }
            catch (Exception)
            {
            }
            motor.Dispose();
        }
        Relevar();
    }

    static string[] Apuntes()
    {
        var lineas = new[] { "", "", "", "", "" };
        try
        {
            if (!File.Exists(Ajuste)) return lineas;
            var leidas = File.ReadAllLines(Ajuste);
            Array.Copy(leidas, lineas, Math.Min(leidas.Length, lineas.Length));
        }
        catch (Exception)
        {
        }
        return lineas;
    }

    static void Apuntar(string[] lineas)
    {
        Directory.CreateDirectory(Datos);
        File.WriteAllLines(Ajuste, lineas);
    }

    static string Ruta(string[] apuntes) => apuntes[2] == "" ? "" : Path.Combine(Taller, Path.GetFileName(apuntes[2]));

    static string Edicion(string carpeta)
    {
        try
        {
            if (carpeta == "") return "";
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(carpeta, "manifest.json")));
            var version = json.RootElement.GetProperty("version").GetString() ?? "";
            return string.Concat(version.Where(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-').Take(40)).TrimStart('.', '-');
        }
        catch (Exception)
        {
            return "";
        }
    }

    static void Borrar(string carpeta)
    {
        try
        {
            if (carpeta != "" && Directory.Exists(carpeta)) Directory.Delete(carpeta, true);
        }
        catch (Exception)
        {
        }
    }

    static void Limpiar(string vigente)
    {
        try
        {
            if (!Directory.Exists(Taller)) return;
            foreach (var carpeta in Directory.GetDirectories(Taller))
                if (!string.Equals(carpeta, vigente, StringComparison.OrdinalIgnoreCase)) Borrar(carpeta);
            foreach (var suelto in Directory.GetFiles(Taller)) File.Delete(suelto);
        }
        catch (Exception)
        {
        }
    }

    static async Task<string> Descargar()
    {
        Directory.CreateDirectory(Taller);
        var paso = Path.Combine(Taller, Guid.NewGuid().ToString("N"));
        var zip = paso + ".zip";
        try
        {
            await File.WriteAllBytesAsync(zip, await red.GetByteArrayAsync(Paquete));
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, paso));
            var version = Edicion(paso);
            if (version == "") throw new InvalidDataException();
            var nombre = version;
            for (var n = 2; Directory.Exists(Path.Combine(Taller, nombre)); n++) nombre = version + "-" + n;
            Directory.Move(paso, Path.Combine(Taller, nombre));
            return nombre;
        }
        catch (Exception)
        {
            Borrar(paso);
            throw;
        }
        finally
        {
            File.Delete(zip);
        }
    }

    static async Task<string> Sello()
    {
        try
        {
            using var pedido = new HttpRequestMessage(HttpMethod.Get, Ficha);
            pedido.Headers.UserAgent.ParseAdd(Nombre);
            using var respuesta = await red.SendAsync(pedido);
            if (!respuesta.IsSuccessStatusCode) return "";
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
            foreach (var x in json.RootElement.GetProperty("assets").EnumerateArray())
                if (x.GetProperty("name").GetString() == "extension-chrome.zip") return x.GetProperty("updated_at").GetString() ?? "";
        }
        catch (Exception)
        {
        }
        return "";
    }

    async Task<CoreWebView2BrowserExtension?> Puesta() =>
        (await web.CoreWebView2.Profile.GetBrowserExtensionsAsync()).FirstOrDefault(x => x.Name == Mod);

    async Task Enchufar(string carpeta)
    {
        var puesta = await Puesta();
        if (puesta is null) await web.CoreWebView2.Profile.AddBrowserExtensionAsync(carpeta);
        else if (!puesta.IsEnabled) await puesta.EnableAsync(true);
    }

    async Task Preparar()
    {
        if (!ampliable) return;
        try
        {
            var carpeta = Ruta(Apuntes());
            if (Edicion(carpeta) != "") await Enchufar(carpeta);
        }
        catch (Exception)
        {
        }
    }

    async Task Renovar()
    {
        if (!ampliable) return;
        await cerrojo.WaitAsync();
        try
        {
            if (encendido) await Poner();
        }
        catch (Exception)
        {
        }
        finally
        {
            cerrojo.Release();
        }
    }

    async Task Poner()
    {
        var apuntes = Apuntes();
        var vieja = Ruta(apuntes);
        var falta = Edicion(vieja) == "";
        var hoy = DateTime.UtcNow.ToString("yyyyMMdd");
        if (!falta) Limpiar(vieja);
        if (!falta && apuntes[4] == hoy) return;
        var sello = await Sello();
        if (!falta && (sello == "" || apuntes[3] == "" || apuntes[3] == sello))
        {
            if (sello == "") return;
            apuntes[3] = sello;
            apuntes[4] = hoy;
            Apuntar(apuntes);
            return;
        }
        string nueva;
        try
        {
            nueva = await Descargar();
        }
        catch (Exception)
        {
            if (falta) Fallar("No se pudo descargar");
            return;
        }
        if (await Puesta() is { } puesta) await puesta.RemoveAsync();
        await web.CoreWebView2.Profile.AddBrowserExtensionAsync(Path.Combine(Taller, nueva));
        apuntes[2] = nueva;
        apuntes[3] = sello;
        apuntes[4] = sello == "" ? "" : hoy;
        Apuntar(apuntes);
        cargado = null;
        Nucleo()?.Reload();
        Borrar(vieja);
    }

    void Fallar(string texto)
    {
        fase = texto;
        Informar();
    }

    async Task Verificar(CoreWebView2 nucleo)
    {
        if (!ampliable || !encendido) return;
        try
        {
            for (var i = 0; i < 3; i++)
            {
                if (await nucleo.ExecuteScriptAsync("typeof Vencord") == "\"object\"")
                {
                    cargado = true;
                    Informar();
                    return;
                }
                await Task.Delay(1500);
            }
            if (!encendido) return;
            cargado = false;
            Informar();
        }
        catch (Exception)
        {
        }
    }

    string Linea()
    {
        if (fase != "") return fase;
        if (!encendido) return "Apagado";
        if (!ampliable) return "Reiniciando";
        if (cargado == false) return "No se pudo cargar";
        if (cargado is null) return "Cargando";
        var version = Edicion(Ruta(Apuntes()));
        return version == "" ? "Activo" : "Activo · versión " + version;
    }

    void Informar() => Avisar(new
    {
        vencord = new
        {
            encendido,
            aceptado = Apuntes()[1] == "1",
            estado = Linea(),
            activo = encendido && ampliable && cargado == true && fase == "",
            ocupado = fase == "Descargando"
        }
    });

    async Task Mando(string orden)
    {
        var pedido = orden.Length > 8 ? orden[8..] : "";
        if (pedido != "" && cerrojo.Wait(0))
        {
            try
            {
                if (pedido == "0" && encendido) await Apagar();
                else if (!encendido && (pedido == "acepto" || pedido == "1" && Apuntes()[1] == "1")) await Encender();
            }
            catch (Exception)
            {
            }
            finally
            {
                cerrojo.Release();
            }
        }
        Informar();
    }

    async Task Encender()
    {
        var apuntes = Apuntes();
        apuntes[1] = "1";
        Apuntar(apuntes);
        fase = "";
        try
        {
            if (Edicion(Ruta(apuntes)) == "")
            {
                fase = "Descargando";
                Informar();
                apuntes[2] = await Descargar();
                apuntes[3] = apuntes[4] = "";
            }
            apuntes[0] = "1";
            Apuntar(apuntes);
            encendido = true;
            cargado = null;
            fase = "";
            if (!ampliable)
            {
                Informar();
                await Relanzar();
                return;
            }
            await Enchufar(Ruta(apuntes));
            Nucleo()?.Reload();
        }
        catch (Exception)
        {
            if (fase == "Descargando") fase = "No se pudo descargar";
            else cargado = false;
        }
    }

    async Task Apagar()
    {
        var apuntes = Apuntes();
        apuntes[0] = "0";
        Apuntar(apuntes);
        encendido = false;
        cargado = null;
        fase = "";
        if (!ampliable) return;
        if (await Puesta() is { IsEnabled: true } puesta) await puesta.EnableAsync(false);
        Nucleo()?.Reload();
    }

    CoreWebView2? Nucleo()
    {
        try
        {
            return web.CoreWebView2;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    void Avisar(object dato) => Nucleo()?.PostWebMessageAsJson(JsonSerializer.Serialize(dato));

    void Estado() => Avisar(new { maxima = WindowState == FormWindowState.Maximized });

    void Minimo()
    {
        var area = Screen.FromControl(this).WorkingArea;
        var escala = DeviceDpi / 96.0 * web.ZoomFactor;
        MinimumSize = new Size(Math.Min((int)(800 * escala), area.Width), Math.Min((int)(500 * escala), area.Height));
    }

    void Estirar(int lado)
    {
        if (llena || WindowState != FormWindowState.Normal || lado is not (12 or 13 or 14) || GetAsyncKeyState(SystemInformation.MouseButtonsSwapped ? 2 : 1) >= 0) return;
        var p = Cursor.Position;
        ReleaseCapture();
        PostMessage(Handle, 0xA1, (IntPtr)lado, (IntPtr)((p.Y << 16) | (p.X & 0xFFFF)));
    }

    void Llenar(bool si)
    {
        if (si == llena) return;
        llena = si;
        if (si)
        {
            var pantalla = Screen.FromControl(this).Bounds;
            previo = WindowState;
            WindowState = FormWindowState.Normal;
            anterior = Bounds;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = pantalla;
            return;
        }
        FormBorderStyle = FormBorderStyle.Sizable;
        Bounds = anterior;
        WindowState = previo;
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        if (Nucleo() is not null) Minimo();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (!oculto) return;
        Hide();
        Opacity = 1;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Estado();
        var chica = WindowState == FormWindowState.Minimized;
        if (web.Visible == chica)
        {
            web.Visible = !chica;
            if (!chica) web.Focus();
        }
        Ahorrar(chica || !Visible);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!salir && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Guardar();
            Hide();
            Ahorrar(true);
            return;
        }
        Guardar();
        bandeja.Visible = false;
        base.OnFormClosing(e);
    }

    void Mostrar()
    {
        Show();
        if (WindowState == FormWindowState.Minimized) ShowWindow(Handle, 9);
        Activate();
        Ahorrar(false);
    }

    void Ahorrar(bool si)
    {
        if (Nucleo() is not { } nucleo) return;
        try
        {
            nucleo.MemoryUsageTargetLevel = si
                ? CoreWebView2MemoryUsageTargetLevel.Low
                : CoreWebView2MemoryUsageTargetLevel.Normal;
        }
        catch (Exception)
        {
        }
    }

    static string Recurso(string nombre)
    {
        using var flujo = typeof(Ventana).Assembly.GetManifestResourceStream(nombre)!;
        using var lector = new StreamReader(flujo);
        return lector.ReadToEnd();
    }

    async Task Tono()
    {
        try
        {
            if (Nucleo() is not { } nucleo || !Visible || WindowState == FormWindowState.Minimized) return;
            var partes = (await nucleo.ExecuteScriptAsync(Recurso("tono.js"))).Trim((char)34).Split((char)44);
            if (partes.Length < 3) return;
            var fondo = int.Parse(partes[0]) | int.Parse(partes[1]) << 8 | int.Parse(partes[2]) << 16;
            if (fondo == tono) return;
            tono = fondo;
            DwmSetWindowAttribute(Handle, 34, ref fondo, sizeof(int));
        }
        catch (Exception)
        {
        }
    }

    async Task Orden(string orden)
    {
        try
        {
            if (orden == "min") WindowState = FormWindowState.Minimized;
            else if (orden == "max") WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
            else if (orden == "close") Close();
            else if (orden == "lista") Enviar();
            else if (orden == "estado") Estado();
            else if (orden.StartsWith("borde:") && int.TryParse(orden[6..], out var lado)) Estirar(lado);
            else if (orden == "carpeta") Carpeta();
            else if (orden == "catalogo") await Tienda();
            else if (orden == "comprobar") await Comprobar();
            else if (orden == "vencord" || orden.StartsWith("vencord:")) await Mando(orden);
            else if (orden.StartsWith("cuenta:")) Contar(orden[7..].Split(':'));
            else if (orden.StartsWith("imagen:")) await Miniatura(orden[7..]);
            else if (orden.StartsWith("instalar:")) await Instalar(orden[9..]);
            else if (orden.StartsWith("quitar:")) await Quitar(orden[7..]);
            else if (orden.StartsWith("cambiar:") && Alternar(orden[8..]))
            {
                if (orden.EndsWith(".css", StringComparison.OrdinalIgnoreCase)) await Refrescar();
                else await Aplicar();
            }
        }
        catch (Exception)
        {
            if (orden.StartsWith("imagen:"))
            {
                Avisar(new { sinimagen = orden[7..] });
                return;
            }
            Avisar(new { error = "No se pudo completar. Revisa tu conexión e inténtalo otra vez.", grave = orden == "catalogo" });
            try
            {
                Enviar();
            }
            catch (Exception)
            {
            }
        }
    }

    async Task Refrescar()
    {
        await Cargar();
        if (Nucleo() is not { } nucleo) return;
        await nucleo.ExecuteScriptAsync("document.querySelectorAll(\"style[data-ligero]\").forEach(x=>x.remove());" + string.Join(";", temas));
        Enviar();
    }

    async Task<List<JsonElement>> Lista()
    {
        if (tienda is not null) return tienda;
        using var json = JsonDocument.Parse(await red.GetStringAsync("https://api.betterdiscord.app/v3/store/themes"));
        tienda = json.RootElement.EnumerateArray().Select(x => x.Clone()).OrderByDescending(x => x.GetProperty("downloads").GetInt32()).ToList();
        return tienda;
    }

    async Task Tienda()
    {
        var puestos = Archivos().Select(Path.GetFileName).ToHashSet();
        var catalogo = (await Lista()).Select(x => new
        {
            id = x.GetProperty("id").GetInt32(),
            nombre = x.GetProperty("name").GetString(),
            autor = x.GetProperty("author").GetProperty("display_name").GetString(),
            descripcion = x.GetProperty("description").GetString(),
            descargas = x.GetProperty("downloads").GetInt32(),
            fecha = x.TryGetProperty("latest_release_date", out var dia) && dia.ValueKind == JsonValueKind.String ? dia.GetString() : null,
            apto = aptos.TryGetValue(x.GetProperty("id").GetInt32(), out var vale) ? vale : (bool?)null,
            archivo = Path.GetFileName(x.GetProperty("file_name").GetString()),
            puesto = puestos.Contains(Path.GetFileName(x.GetProperty("file_name").GetString()))
        });
        Avisar(new { catalogo });
    }

    async Task<JsonElement?> Tema(string id)
    {
        foreach (var x in await Lista())
            if (x.GetProperty("id").GetInt32().ToString() == id) return x;
        return null;
    }

    async Task Miniatura(string id)
    {
        if (await Tema(id) is not { } tema) return;
        var ruta = tema.GetProperty("thumbnail_url").GetString();
        if (string.IsNullOrEmpty(ruta) || !ruta.StartsWith((char)47)) return;
        using var respuesta = await red.GetAsync("https://betterdiscord.app" + ruta);
        if (!respuesta.IsSuccessStatusCode) return;
        var tipo = respuesta.Content.Headers.ContentType?.MediaType ?? "image/png";
        if (!tipo.StartsWith("image/")) return;
        var datos = "data:" + tipo + ";base64," + Convert.ToBase64String(await respuesta.Content.ReadAsByteArrayAsync());
        Avisar(new { imagen = new { id, datos } });
    }

    static async Task<string> Hoja(Uri origen, int fondo, Action? falta = null)
    {
        var texto = await red.GetStringAsync(origen);
        string Propio(int inicio, int largo) => fondo > 0 ? Rebasar(texto.Substring(inicio, largo), origen) : texto.Substring(inicio, largo);
        if (fondo >= 4) return Propio(0, texto.Length);
        var partes = new System.Text.StringBuilder();
        var desde = 0;
        foreach (System.Text.RegularExpressions.Match hallado in Importa.Matches(texto))
        {
            partes.Append(Propio(desde, hallado.Index - desde));
            desde = hallado.Index + hallado.Length;
            var ruta = Enumerable.Range(1, 5).Select(i => hallado.Groups[i]).First(g => g.Success).Value.Trim();
            if (!Uri.TryCreate(origen, ruta, out var otra) || otra.Scheme != Uri.UriSchemeHttps) continue;
            try
            {
                partes.Append(await Hoja(otra, fondo + 1, falta)).Append((char)10);
            }
            catch (Exception)
            {
                falta?.Invoke();
            }
        }
        partes.Append(Propio(desde, texto.Length - desde));
        return partes.ToString();
    }

    static string Rebasar(string texto, Uri origen) => Enlace.Replace(texto, m =>
    {
        var r = m.Groups[2].Value.Trim();
        if (r.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || r.StartsWith((char)35) || r.Contains((char)40) || !Uri.TryCreate(origen, r, out var abs)) return m.Value;
        return "url(\"" + abs.AbsoluteUri + "\")";
    });

    static string Guardado(JsonElement tema)
    {
        var version = tema.TryGetProperty("version", out var dato) ? dato.ToString() : "";
        var limpia = string.Concat(version.Where(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-').Take(40));
        return Path.Combine(Almacen, tema.GetProperty("id").GetInt32() + "-" + limpia + ".css");
    }

    static async Task<(string Hoja, bool Entera)> Aplanada(JsonElement tema)
    {
        var ruta = Guardado(tema);
        if (File.Exists(ruta) && DateTime.UtcNow - File.GetLastWriteTimeUtc(ruta) < TimeSpan.FromDays(1)) return (await File.ReadAllTextAsync(ruta), true);
        var fuente = tema.GetProperty("latest_source_url").GetString();
        if (!Uri.TryCreate(fuente, UriKind.Absolute, out var origen) || origen.Scheme != Uri.UriSchemeHttps) throw new InvalidOperationException();
        var entera = true;
        var hoja = await Hoja(origen, 0, () => entera = false);
        if (entera) Conservar(ruta, hoja);
        return (hoja, entera);
    }

    static void Conservar(string ruta, string hoja)
    {
        var paso = ruta + "." + Guid.NewGuid().ToString("N");
        try
        {
            Directory.CreateDirectory(Almacen);
            File.WriteAllText(paso, hoja);
            File.Move(paso, ruta, true);
        }
        catch (Exception)
        {
            try
            {
                File.Delete(paso);
            }
            catch (Exception)
            {
            }
        }
    }

    static void Depurar(HashSet<string> vigentes)
    {
        try
        {
            if (!Directory.Exists(Almacen)) return;
            foreach (var ruta in Directory.GetFiles(Almacen))
                if (!vigentes.Contains(Path.GetFileName(ruta))) File.Delete(ruta);
        }
        catch (Exception)
        {
        }
    }

    static string[] Usadas(string hoja) => Clase.Matches(Relleno.Replace(hoja, "")).Select(m => m.Groups[1].Value).Distinct().Take(600).ToArray();

    static async Task<string[]?> Examen(JsonElement tema)
    {
        var (hoja, entera) = await Aplanada(tema);
        var usadas = Usadas(hoja);
        return entera || usadas.Length >= 5 ? usadas : null;
    }

    async Task Comprobar()
    {
        var todos = await Lista();
        foreach (var (id, lista) in clases) Avisar(new { clases = new { id, lista } });
        revision ??= Revisar(todos);
    }

    async Task Revisar(List<JsonElement> todos)
    {
        await Task.Run(() => Depurar(todos.Select(x => Path.GetFileName(Guardado(x))).ToHashSet()));
        var cola = new Queue<JsonElement>(todos);
        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Obrero(cola)));
        System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
        GC.Collect();
    }

    async Task Obrero(Queue<JsonElement> cola)
    {
        while (!IsDisposed && cola.TryDequeue(out var tema))
        {
            try
            {
                string[]? usadas = null;
                try
                {
                    usadas = await Task.Run(() => Examen(tema));
                }
                catch (Exception)
                {
                }
                Anotar(tema.GetProperty("id").GetInt32(), usadas);
            }
            catch (Exception)
            {
            }
        }
    }

    void Anotar(int id, string[]? usadas)
    {
        if (aptos.ContainsKey(id)) return;
        if (usadas is null || usadas.Length < 5)
        {
            Dictar(id, usadas is not null);
            return;
        }
        clases[id] = usadas;
        Avisar(new { clases = new { id, lista = usadas } });
    }

    void Dictar(int id, bool vale)
    {
        aptos[id] = vale;
        clases.Remove(id);
        Avisar(new { apto = new { id, vale } });
    }

    void Contar(string[] partes)
    {
        if (partes.Length != 2 || !int.TryParse(partes[0], out var id) || !int.TryParse(partes[1], out var halladas)) return;
        if (clases.TryGetValue(id, out var usadas)) Dictar(id, halladas * 2 >= usadas.Length);
    }

    static async Task<(string Tipo, byte[] Datos)?> Figura(Uri ruta, long tope)
    {
        if (tope <= 0) return null;
        try
        {
            using var plazo = new CancellationTokenSource(TimeSpan.FromSeconds(25));
            using var respuesta = await red.GetAsync(ruta, HttpCompletionOption.ResponseHeadersRead, plazo.Token);
            if (!respuesta.IsSuccessStatusCode || respuesta.Content.Headers.ContentLength > tope) return null;
            var tipo = respuesta.Content.Headers.ContentType?.MediaType ?? "";
            if (!tipo.StartsWith("image/") && !Figuras.TryGetValue(Path.GetExtension(ruta.AbsolutePath).ToLowerInvariant(), out tipo)) return null;
            await using var flujo = await respuesta.Content.ReadAsStreamAsync(plazo.Token);
            using var copia = new MemoryStream();
            var trozo = new byte[81920];
            int leido;
            while ((leido = await flujo.ReadAsync(trozo, plazo.Token)) > 0)
            {
                if (copia.Length + leido > tope) return null;
                copia.Write(trozo, 0, leido);
            }
            return (tipo, copia.ToArray());
        }
        catch (Exception)
        {
            return null;
        }
    }

    static async Task<string> Incrustar(string hoja)
    {
        var letras = Letra.Matches(hoja).Select(m => (m.Index, Fin: m.Index + m.Length)).ToList();
        Uri? Externa(System.Text.RegularExpressions.Match m)
        {
            if (letras.Any(t => m.Index >= t.Index && m.Index < t.Fin)) return null;
            if (!Uri.TryCreate(m.Groups[2].Value.Trim(), UriKind.Absolute, out var ruta) || ruta.Scheme != Uri.UriSchemeHttps) return null;
            if (Abiertos.Any(d => ruta.Host == d || ruta.Host.EndsWith("." + d))) return null;
            return Ajenos.Contains(Path.GetExtension(ruta.AbsolutePath).ToLowerInvariant()) ? null : ruta;
        }
        var hechas = new Dictionary<string, string?>();
        long gastado = 0;
        foreach (System.Text.RegularExpressions.Match m in Enlace.Matches(hoja))
        {
            if (Externa(m) is not { } ruta || hechas.ContainsKey(ruta.AbsoluteUri)) continue;
            var figura = await Figura(ruta, Math.Min(6L << 20, (20L << 20) - gastado));
            hechas[ruta.AbsoluteUri] = figura is { } hallada ? "data:" + hallada.Tipo + ";base64," + Convert.ToBase64String(hallada.Datos) : null;
            gastado += figura?.Datos.Length ?? 0;
        }
        return Enlace.Replace(hoja, m => Externa(m) is { } ruta && hechas.GetValueOrDefault(ruta.AbsoluteUri) is { } datos ? "url(\"" + datos + "\")" : m.Value);
    }

    async Task Instalar(string id)
    {
        if (await Tema(id) is not { } tema) throw new InvalidOperationException();
        var nombre = Path.GetFileName(tema.GetProperty("file_name").GetString());
        if (string.IsNullOrEmpty(nombre) || !nombre.EndsWith(".css", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
        var hoja = await Task.Run(async () => await Incrustar((await Aplanada(tema)).Hoja));
        Directory.CreateDirectory(Extras);
        await File.WriteAllTextAsync(Path.Combine(Extras, nombre), hoja);
        var fuera = Fuera();
        if (fuera.Remove(nombre)) File.WriteAllLines(Apagados, fuera);
        await Refrescar();
    }

    async Task Quitar(string nombre)
    {
        var ruta = Archivos().FirstOrDefault(r => Path.GetFileName(r) == nombre);
        if (ruta is null)
        {
            Enviar();
            return;
        }
        File.Delete(ruta);
        if (ruta.EndsWith(".css", StringComparison.OrdinalIgnoreCase)) await Refrescar();
        else await Aplicar();
    }

    void Enviar()
    {
        var fuera = Fuera();
        var extras = Archivos().Select(Path.GetFileName).Select(n => new { nombre = n, activo = !fuera.Contains(n!) });
        Avisar(new { extras });
    }

    static void Carpeta()
    {
        Directory.CreateDirectory(Extras);
        Process.Start(new ProcessStartInfo(Extras) { UseShellExecute = true });
    }

    static bool Alternar(string nombre)
    {
        if (!Archivos().Any(r => Path.GetFileName(r) == nombre)) return false;
        var lista = Fuera();
        if (!lista.Remove(nombre)) lista.Add(nombre);
        File.WriteAllLines(Apagados, lista);
        return true;
    }

    static void Estrenar()
    {
        try
        {
            if (File.Exists(Estreno)) return;
            Directory.CreateDirectory(Datos);
            File.WriteAllText(Estreno, "1");
            ConWindows(true);
        }
        catch (Exception)
        {
        }
    }

    static string[] Archivos() => Directory.Exists(Extras)
        ? Directory.GetFiles(Extras).Where(r => r.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || r.EndsWith(".css", StringComparison.OrdinalIgnoreCase)).Order().ToArray()
        : [];

    static HashSet<string> Fuera() => File.Exists(Apagados) ? File.ReadAllLines(Apagados).ToHashSet() : [];

    async Task Cargar()
    {
        if (Nucleo() is not { } nucleo) return;
        await turno.WaitAsync();
        try
        {
            await Registrar(nucleo);
        }
        finally
        {
            turno.Release();
        }
    }

    void Aviso()
    {
        var nucleo = Nucleo();
        if (nucleo is null) return;
        var motor = nucleo.BrowserProcessId;
        EnumWindows((ventana, _) =>
        {
            if (!IsWindowVisible(ventana)) return true;
            GetWindowThreadProcessId(ventana, out var proceso);
            if (proceso != motor || !GetWindowRect(ventana, out var marco)) return true;
            var alto = marco.Abajo - marco.Arriba;
            if (alto <= 0 || alto > LogicalToDeviceUnits(90)) return true;
            var nombre = new System.Text.StringBuilder(64);
            GetClassName(ventana, nombre, 64);
            if (!nombre.ToString().StartsWith("Chrome_WidgetWin")) return true;
            var titulo = new System.Text.StringBuilder(160);
            GetWindowText(ventana, titulo, 160);
            if (titulo.ToString().Contains("discord.com")) ShowWindow(ventana, 0);
            return true;
        }, IntPtr.Zero);
    }

    const string Velado = "[class*=nowPlayingColumn_]{background:rgba(0,0,0,.35)!important}[class*=panels_] [class*=wrapperVisible_],[class*=guilds_] [class*=tree_]{background:transparent!important}\n";

    async Task Registrar(CoreWebView2 nucleo)
    {
        foreach (var id in puestos) nucleo.RemoveScriptToExecuteOnDocumentCreated(id);
        puestos.Clear();
        temas.Clear();
        var fuera = Fuera();
        foreach (var ruta in Archivos())
        {
            if (fuera.Contains(Path.GetFileName(ruta))) continue;
            var texto = await File.ReadAllTextAsync(ruta);
            var cuerpo = ruta.EndsWith(".css", StringComparison.OrdinalIgnoreCase)
                ? $"const e=document.createElement(\"style\");e.dataset.ligero=\"1\";e.textContent={JsonSerializer.Serialize(Velado + texto)};const p=()=>document.documentElement.appendChild(e);document.documentElement?p():addEventListener(\"DOMContentLoaded\",p);"
                : texto;
            var codigo = $"(()=>{{if(!location.hostname.endsWith(\"discord.com\"))return;try{{{cuerpo}\n}}catch(e){{console.error(e)}}}})()";
            if (ruta.EndsWith(".css", StringComparison.OrdinalIgnoreCase)) temas.Add(codigo);
            puestos.Add(await nucleo.AddScriptToExecuteOnDocumentCreatedAsync(codigo));
        }
    }

    async Task Aplicar()
    {
        await Cargar();
        Nucleo()?.Reload();
    }

    void Listar()
    {
        extras.DropDownItems.Clear();
        var fuera = Fuera();
        foreach (var ruta in Archivos())
        {
            var nombre = Path.GetFileName(ruta);
            var opcion = new ToolStripMenuItem(nombre) { Checked = !fuera.Contains(nombre) };
            opcion.Click += async (_, _) =>
            {
                var lista = Fuera();
                if (!lista.Remove(nombre)) lista.Add(nombre);
                File.WriteAllLines(Apagados, lista);
                await Aplicar();
            };
            extras.DropDownItems.Add(opcion);
        }
        if (extras.DropDownItems.Count > 0) extras.DropDownItems.Add(new ToolStripSeparator());
        extras.DropDownItems.Add("Abrir carpeta", null, (_, _) =>
        {
            Directory.CreateDirectory(Extras);
            Process.Start(new ProcessStartInfo(Extras) { UseShellExecute = true });
        });
        extras.DropDownItems.Add("Aplicar cambios", null, async (_, _) => await Aplicar());
    }

    void Oficial()
    {
        try
        {
            var raiz = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Discord");
            var ruta = Directory.GetDirectories(raiz, "app-*").OrderDescending().Select(c => Path.Combine(c, "Discord.exe")).FirstOrDefault(File.Exists);
            if (ruta is null) return;
            var manos = new IntPtr[1];
            if (PrivateExtractIcons(ruta, 0, 48, 48, manos, null, 1, 0) == 0 || manos[0] == IntPtr.Zero) return;
            using (var grande = Icon.FromHandle(manos[0])) lienzo = grande.ToBitmap();
            DestroyIcon(manos[0]);
            var icono = Icon.FromHandle(lienzo.GetHicon());
            Icon = icono;
            var chico = new IntPtr[1];
            var lado = SystemInformation.SmallIconSize;
            bandeja.Icon = PrivateExtractIcons(ruta, 0, lado.Width, lado.Height, chico, null, 1, 0) > 0 && chico[0] != IntPtr.Zero
                ? Icon.FromHandle(chico[0])
                : icono;
            fijo = true;
        }
        catch (Exception)
        {
        }
    }

    static System.Drawing.Drawing2D.GraphicsPath Pildora(Rectangle zona)
    {
        var forma = new System.Drawing.Drawing2D.GraphicsPath();
        forma.AddArc(zona.X, zona.Y, zona.Height, zona.Height, 90, 180);
        forma.AddArc(zona.Right - zona.Height, zona.Y, zona.Height, zona.Height, 270, 180);
        forma.CloseFigure();
        return forma;
    }

    void Globo(string titulo)
    {
        if (lienzo is null) return;
        var hallado = System.Text.RegularExpressions.Regex.Match(titulo, @"^\((\d+)\)");
        var nueva = !hallado.Success ? "" : hallado.Groups[1].Value.Length > 1 ? "9+" : hallado.Groups[1].Value;
        if (nueva == cuenta && marcado is not null) return;
        cuenta = nueva;
        try
        {
            using var cuadro = new Bitmap(lienzo);
            if (nueva != "")
            {
                using var g = Graphics.FromImage(cuadro);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                var ancho = nueva.Length > 1 ? 32 : 24;
                var zona = new Rectangle(48 - ancho, 0, ancho, 24);
                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                using (var hueco = Pildora(Rectangle.Inflate(zona, 3, 3)))
                using (var nada = new SolidBrush(Color.Transparent))
                    g.FillPath(nada, hueco);
                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                using var forma = Pildora(zona);
                using var rojo = new SolidBrush(Color.FromArgb(237, 66, 69));
                g.FillPath(rojo, forma);
                using var letra = new Font("Segoe UI", 17, FontStyle.Bold, GraphicsUnit.Pixel);
                using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(nueva, letra, Brushes.White, new RectangleF(zona.X, zona.Y - 1, zona.Width, zona.Height), centro);
            }
            var nuevo = Icon.FromHandle(cuadro.GetHicon());
            var viejo = marcado;
            marcado = nuevo;
            Icon = nuevo;
            if (viejo is not null) DestroyIcon(viejo.Handle);
        }
        catch (Exception)
        {
        }
    }

    void Titulo(string titulo)
    {
        Globo(titulo);
        Text = string.IsNullOrWhiteSpace(titulo) ? "Discord" : titulo;
        bandeja.Text = Text.Length > 60 ? Text[..60] : Text;
    }

    async Task Icono(CoreWebView2 nucleo)
    {
        if (fijo) return;
        try
        {
            using var datos = await nucleo.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png);
            if (datos is null || datos.Length == 0) return;
            using var imagen = new Bitmap(datos);
            var nuevo = Icon.FromHandle(imagen.GetHicon());
            var viejo = propio;
            propio = nuevo;
            Icon = nuevo;
            bandeja.Icon = nuevo;
            if (viejo is not null) DestroyIcon(viejo.Handle);
        }
        catch (Exception)
        {
        }
    }

    static void Permiso(object? origen, CoreWebView2PermissionRequestedEventArgs e)
    {
        var sitio = new Uri(e.Uri).Host;
        var propio = sitio == "discord.com" || sitio.EndsWith(".discord.com");
        var pedido = e.PermissionKind is CoreWebView2PermissionKind.Microphone
            or CoreWebView2PermissionKind.Camera
            or CoreWebView2PermissionKind.Notifications
            or CoreWebView2PermissionKind.ClipboardRead;
        if (propio && pedido) e.State = CoreWebView2PermissionState.Allow;
    }

    static void Reparar()
    {
        try
        {
            using var clave = Registry.CurrentUser.OpenSubKey(Arranque, true);
            if (clave?.GetValue(Nombre) is not string actual) return;
            var partes = actual.Split((char)34);
            var registrado = partes.Length > 1 ? partes[1] : actual;
            if (!File.Exists(registrado)) clave.SetValue(Nombre, $"\"{Environment.ProcessPath}\" --oculto");
        }
        catch (Exception)
        {
        }
    }

    static bool ConWindows()
    {
        using var clave = Registry.CurrentUser.OpenSubKey(Arranque);
        return clave?.GetValue(Nombre) is not null;
    }

    static void ConWindows(bool si)
    {
        using var clave = Registry.CurrentUser.OpenSubKey(Arranque, true);
        if (clave is null) return;
        if (si) clave.SetValue(Nombre, $"\"{Environment.ProcessPath}\" --oculto");
        else clave.DeleteValue(Nombre, false);
    }

    void Colocar()
    {
        try
        {
            var p = File.ReadAllText(Sitio).Split(',').Select(int.Parse).ToArray();
            var zona = new Rectangle(p[0], p[1], p[2], p[3]);
            if (!Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(zona))) return;
            var area = Screen.FromRectangle(zona).WorkingArea;
            var borde = 8 * DeviceDpi / 96;
            zona.Width = Math.Min(zona.Width, area.Width + borde * 2);
            zona.Height = Math.Min(zona.Height, area.Height + borde);
            zona.X = Math.Clamp(zona.X, area.Left - borde, area.Right + borde - zona.Width);
            zona.Y = Math.Clamp(zona.Y, area.Top, area.Bottom + borde - zona.Height);
            StartPosition = FormStartPosition.Manual;
            Bounds = zona;
            if (p[4] == 1) WindowState = FormWindowState.Maximized;
        }
        catch (Exception)
        {
        }
    }

    void Guardar()
    {
        try
        {
            var zona = llena ? anterior : WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            var maxima = (llena ? previo : WindowState) == FormWindowState.Maximized;
            Directory.CreateDirectory(Datos);
            File.WriteAllText(Sitio, $"{zona.X},{zona.Y},{zona.Width},{zona.Height},{(maxima ? 1 : 0)}");
        }
        catch (Exception)
        {
        }
    }
}
