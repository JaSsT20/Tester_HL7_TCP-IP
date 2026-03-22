using System.Net.Sockets;

namespace Tester_HL7_TCP_IP.Services
{
    /// <summary>
    /// Estado de actividad de I/O que el servicio reporta al formulario.
    /// </summary>
    public enum ActivityStatus { Idle, Sending, Receiving }

    /// <summary>
    /// Cliente TCP para enviar y recibir mensajes HL7 con enmarcado MLLP.
    /// Toda la I/O se realiza en segundo plano; los eventos se disparan
    /// desde hilos de trabajo y deben marshalearse al hilo de UI mediante
    /// Control.BeginInvoke o SynchronizationContext.
    /// </summary>
    public sealed class Hl7TcpClientService : IDisposable
    {
        // ── Eventos ──────────────────────────────────────────────────────────────
        public event EventHandler?              Connected;
        public event EventHandler?              Disconnected;
        public event EventHandler<string>?      MessageReceived;
        public event EventHandler<ActivityStatus>? ActivityChanged;
        public event EventHandler<string>?      ErrorOccurred;

        // ── Estado interno ───────────────────────────────────────────────────────
        private TcpClient?           _client;
        private NetworkStream?       _stream;
        private CancellationTokenSource? _cts;
        private Task?                _receiveTask;
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private bool _disposed;

        public bool IsConnected => _client?.Connected == true && _stream != null;

        // ── Conexión ─────────────────────────────────────────────────────────────

        public async Task ConnectAsync(string host, int port)
        {
            if (IsConnected) return;

            try
            {
                _cts    = new CancellationTokenSource();
                _client = new TcpClient();
                await _client.ConnectAsync(host, port, _cts.Token);
                _stream = _client.GetStream();

                Connected?.Invoke(this, EventArgs.Empty);
                _receiveTask = Task.Run(() => ReceiveLoopAsync(_cts.Token), _cts.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                CleanupSocket();
            }
        }

        // ── Desconexión ──────────────────────────────────────────────────────────

        public void Disconnect()
        {
            _cts?.Cancel();
            CleanupSocket();
        }

        private void CleanupSocket()
        {
            _stream?.Close();
            _stream = null;
            _client?.Close();
            _client = null;
        }

        // ── Envío ────────────────────────────────────────────────────────────────

        public async Task SendAsync(string hl7Message)
        {
            if (_stream == null)
            {
                ErrorOccurred?.Invoke(this, "No hay conexión activa.");
                return;
            }

            await _sendLock.WaitAsync();
            try
            {
                ActivityChanged?.Invoke(this, ActivityStatus.Sending);
                byte[] frame = Hl7MllpFraming.Wrap(hl7Message);
                await _stream.WriteAsync(frame);
                await _stream.FlushAsync();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error al enviar: {ex.Message}");
                CleanupSocket();
                Disconnected?.Invoke(this, EventArgs.Empty);
            }
            finally
            {
                ActivityChanged?.Invoke(this, ActivityStatus.Idle);
                _sendLock.Release();
            }
        }

        // ── Bucle de recepción ───────────────────────────────────────────────────

        private async Task ReceiveLoopAsync(CancellationToken ct)
        {
            byte[] readBuf = new byte[8192];
            byte[] accumulator = new byte[65536];
            int    accumulated = 0;

            try
            {
                while (!ct.IsCancellationRequested && _stream != null)
                {
                    ActivityChanged?.Invoke(this, ActivityStatus.Idle);
                    int read = await _stream.ReadAsync(readBuf, 0, readBuf.Length, ct);

                    if (read == 0) break; // el servidor cerró la conexión

                    ActivityChanged?.Invoke(this, ActivityStatus.Receiving);

                    // Evitar desbordamiento del acumulador
                    if (accumulated + read > accumulator.Length)
                    {
                        accumulated = 0;
                    }

                    Array.Copy(readBuf, 0, accumulator, accumulated, read);
                    accumulated += read;

                    while (Hl7MllpFraming.TryExtract(accumulator, accumulated,
                                                     out string msg, out int consumed))
                    {
                        MessageReceived?.Invoke(this, msg);
                        int remaining = accumulated - consumed;
                        if (remaining > 0)
                            Array.Copy(accumulator, consumed, accumulator, 0, remaining);
                        accumulated = remaining;
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error de recepción: {ex.Message}");
            }
            finally
            {
                ActivityChanged?.Invoke(this, ActivityStatus.Idle);
                CleanupSocket();
                Disconnected?.Invoke(this, EventArgs.Empty);
            }
        }

        // ── Dispose ──────────────────────────────────────────────────────────────

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Disconnect();
            _cts?.Dispose();
            _sendLock.Dispose();
        }
    }
}
