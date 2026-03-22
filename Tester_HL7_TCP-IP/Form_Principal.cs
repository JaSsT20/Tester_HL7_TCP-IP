using Tester_HL7_TCP_IP.Services;

namespace Tester_HL7_TCP_IP
{
    public partial class Form_Principal : Form
    {
        private readonly Hl7TcpClientService _service;

        public Form_Principal()
        {
            InitializeComponent();
            _service = new Hl7TcpClientService();
            SubscribeServiceEvents();
        }

        // ─── Suscripción a eventos del servicio ─────────────────────────────────

        private void SubscribeServiceEvents()
        {
            _service.Connected    += OnServiceConnected;
            _service.Disconnected += OnServiceDisconnected;
            _service.MessageReceived += OnMessageReceived;
            _service.ActivityChanged += OnActivityChanged;
            _service.ErrorOccurred   += OnServiceError;
        }

        // ─── Carga del formulario ────────────────────────────────────────────────

        private void Form_Principal_Load(object sender, EventArgs e)
        {
            SetStatus(AppStatus.Disconnected);
            AppendLog("Aplicación iniciada.");
        }

        // ─── Botón Conectar ──────────────────────────────────────────────────────

        private async void BtnConectar_Click(object sender, EventArgs e)
        {
            string host = TxtHost.Text.Trim();
            if (!int.TryParse(CmbPuerto.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                AppendLog("Puerto inválido. Ingrese un número entre 1 y 65535.");
                return;
            }
            if (string.IsNullOrWhiteSpace(host))
            {
                AppendLog("Debe indicar un host o dirección IP.");
                return;
            }

            SetStatus(AppStatus.Connecting);
            AppendLog($"Conectando a {host}:{port}…");
            await _service.ConnectAsync(host, port);
        }

        // ─── Botón Desconectar ───────────────────────────────────────────────────

        private void BtnDesconectar_Click(object sender, EventArgs e)
        {
            SetStatus(AppStatus.Disconnecting);
            AppendLog("Desconectando…");
            _service.Disconnect();
        }

        // ─── Botón Enviar ────────────────────────────────────────────────────────

        private async void BtnEnviar_Click(object sender, EventArgs e)
        {
            string mensaje = TxtMensajeEnvio.Text;
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                AppendLog("El mensaje está vacío.");
                return;
            }

            AppendLog("Enviando mensaje HL7…");
            await _service.SendAsync(mensaje);
        }

        // ─── Foco en cuadro de envío ─────────────────────────────────────────────

        private void TxtMensajeEnvio_Enter(object sender, EventArgs e)
        {
            if (_service.IsConnected)
                SetStatus(AppStatus.BuildingMessage);
        }

        private void TxtMensajeEnvio_Leave(object sender, EventArgs e)
        {
            if (_service.IsConnected && LblEstado.Tag is AppStatus s
                && s == AppStatus.BuildingMessage)
            {
                SetStatus(AppStatus.Connected);
            }
        }

        // ─── Manejadores de eventos del servicio ─────────────────────────────────

        private void OnServiceConnected(object? sender, EventArgs e)
        {
            SafeInvoke(() =>
            {
                SetStatus(AppStatus.Connected);
                AppendLog($"Conectado a {TxtHost.Text.Trim()}:{CmbPuerto.Text.Trim()}.");
            });
        }

        private void OnServiceDisconnected(object? sender, EventArgs e)
        {
            SafeInvoke(() =>
            {
                SetStatus(AppStatus.Disconnected);
                AppendLog("Conexión cerrada.");
            });
        }

        private void OnMessageReceived(object? sender, string message)
        {
            SafeInvoke(() =>
            {
                TxtRespuesta.Text = message;
                AppendLog("Mensaje HL7 recibido.");
            });
        }

        private void OnActivityChanged(object? sender, ActivityStatus activity)
        {
            SafeInvoke(() =>
            {
                switch (activity)
                {
                    case ActivityStatus.Sending:
                        SetStatus(AppStatus.Sending);
                        break;
                    case ActivityStatus.Receiving:
                        SetStatus(AppStatus.Receiving);
                        break;
                    case ActivityStatus.Idle:
                        if (_service.IsConnected) SetStatus(AppStatus.Connected);
                        break;
                }
            });
        }

        private void OnServiceError(object? sender, string errorMessage)
        {
            SafeInvoke(() =>
            {
                SetStatus(AppStatus.Error);
                AppendLog($"Error: {errorMessage}");
                // Tras error de conexión o I/O volver al estado desconectado
                Task.Delay(1500).ContinueWith(_ => SafeInvoke(() =>
                {
                    if (!_service.IsConnected) SetStatus(AppStatus.Disconnected);
                }));
            });
        }

        // ─── Máquina de estados de la UI ─────────────────────────────────────────

        private enum AppStatus
        {
            Disconnected,
            Connecting,
            Connected,
            BuildingMessage,
            Sending,
            Receiving,
            Disconnecting,
            Error
        }

        private void SetStatus(AppStatus status)
        {
            LblEstado.Tag = status;

            (string text, Color fg, bool canConnect, bool canDisconnect, bool canSend) = status switch
            {
                AppStatus.Disconnected    => ("● Desconectado",          Color.DarkRed,       true,  false, false),
                AppStatus.Connecting      => ("◌ Conectando…",           Color.DarkOrange,    false, false, false),
                AppStatus.Connected       => ("● Conectado",             Color.DarkGreen,     false, true,  true),
                AppStatus.BuildingMessage => ("✎ Armando mensaje…",      Color.DarkBlue,      false, true,  true),
                AppStatus.Sending         => ("▶ Enviando mensaje…",     Color.DarkOrange,    false, true,  false),
                AppStatus.Receiving       => ("▼ Recibiendo datos…",     Color.DarkBlue,      false, true,  false),
                AppStatus.Disconnecting   => ("◌ Desconectando…",        SystemColors.GrayText, false, false, false),
                AppStatus.Error           => ("✖ Error",                 Color.DarkRed,       true,  false, false),
                _                         => ("● Desconectado",          Color.DarkRed,       true,  false, false),
            };

            LblEstado.Text      = text;
            LblEstado.ForeColor = fg;
            BtnConectar.Enabled    = canConnect;
            BtnDesconectar.Enabled = canDisconnect;
            BtnEnviar.Enabled      = canSend;
        }

        // ─── Historial ───────────────────────────────────────────────────────────

        private void AppendLog(string message)
        {
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            if (InvokeRequired)
            {
                BeginInvoke(() => AppendLog(message));
                return;
            }
            TxtHistorial.AppendText(line + Environment.NewLine);
            TxtHistorial.ScrollToCaret();
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        private void SafeInvoke(Action action)
        {
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        // ─── Limpieza al cerrar ───────────────────────────────────────────────────

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _service.Disconnect();
            _service.Dispose();
            base.OnFormClosing(e);
        }
    }
}
