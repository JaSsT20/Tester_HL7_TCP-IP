namespace Tester_HL7_TCP_IP.Services
{
    /// <summary>
    /// Utilidades para el protocolo MLLP (Minimal Lower Layer Protocol).
    /// Cada frame HL7 se envuelve con:
    ///   0x0B  + texto HL7 (segmentos separados por \r) + 0x1C + 0x0D
    /// </summary>
    internal static class Hl7MllpFraming
    {
        private const byte StartBlock  = 0x0B;
        private const byte EndBlock    = 0x1C;
        private const byte CarriageRet = 0x0D;

        /// <summary>
        /// Envuelve un mensaje HL7 en los bytes MLLP correspondientes.
        /// Los segmentos que usa \n como separador se normalizan a \r.
        /// </summary>
        public static byte[] Wrap(string hl7Message)
        {
            string normalized = hl7Message.Replace("\r\n", "\r").Replace('\n', '\r');
            byte[] body = System.Text.Encoding.UTF8.GetBytes(normalized);

            byte[] frame = new byte[body.Length + 3];
            frame[0] = StartBlock;
            body.CopyTo(frame, 1);
            frame[body.Length + 1] = EndBlock;
            frame[body.Length + 2] = CarriageRet;
            return frame;
        }

        /// <summary>
        /// Intenta extraer un frame MLLP completo del buffer acumulado.
        /// Retorna true y el mensaje decodificado si lo encuentra;
        /// en tal caso <paramref name="consumed"/> indica cuántos bytes debe
        /// consumir el llamador del buffer.
        /// </summary>
        public static bool TryExtract(byte[] buffer, int length,
                                      out string message, out int consumed)
        {
            message  = string.Empty;
            consumed = 0;

            int start = -1;
            for (int i = 0; i < length; i++)
            {
                if (buffer[i] == StartBlock) { start = i; break; }
            }
            if (start < 0) return false;

            for (int i = start + 1; i < length - 1; i++)
            {
                if (buffer[i] == EndBlock && buffer[i + 1] == CarriageRet)
                {
                    int bodyLen = i - start - 1;
                    message  = System.Text.Encoding.UTF8.GetString(buffer, start + 1, bodyLen);
                    consumed = i + 2;
                    return true;
                }
            }
            return false;
        }
    }
}
