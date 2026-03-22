namespace Tester_HL7_TCP_IP
{
    partial class Form_Principal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            PnlTop = new Panel();
            LblHost = new Label();
            TxtHost = new TextBox();
            LblPuerto = new Label();
            CmbPuerto = new ComboBox();
            BtnConectar = new Button();
            BtnDesconectar = new Button();
            LblEstado = new Label();
            PnlContent = new TableLayoutPanel();
            PnlSend = new Panel();
            TxtMensajeEnvio = new RichTextBox();
            LblMensaje = new Label();
            BtnEnviar = new Button();
            rightLayout = new TableLayoutPanel();
            PnlRecv = new Panel();
            TxtRespuesta = new RichTextBox();
            LblRespuesta = new Label();
            PnlLog = new Panel();
            TxtHistorial = new RichTextBox();
            LblHistorial = new Label();
            PnlTop.SuspendLayout();
            PnlContent.SuspendLayout();
            PnlSend.SuspendLayout();
            rightLayout.SuspendLayout();
            PnlRecv.SuspendLayout();
            PnlLog.SuspendLayout();
            SuspendLayout();
            // 
            // PnlTop
            // 
            PnlTop.BackColor = SystemColors.Control;
            PnlTop.Controls.Add(LblHost);
            PnlTop.Controls.Add(TxtHost);
            PnlTop.Controls.Add(LblPuerto);
            PnlTop.Controls.Add(CmbPuerto);
            PnlTop.Controls.Add(BtnConectar);
            PnlTop.Controls.Add(BtnDesconectar);
            PnlTop.Controls.Add(LblEstado);
            PnlTop.Dock = DockStyle.Top;
            PnlTop.Location = new Point(0, 0);
            PnlTop.Margin = new Padding(3, 4, 3, 4);
            PnlTop.Name = "PnlTop";
            PnlTop.Padding = new Padding(9, 8, 9, 8);
            PnlTop.Size = new Size(1257, 69);
            PnlTop.TabIndex = 1;
            // 
            // LblHost
            // 
            LblHost.AutoSize = true;
            LblHost.Font = new Font("Segoe UI", 9F);
            LblHost.ForeColor = SystemColors.ControlText;
            LblHost.Location = new Point(9, 21);
            LblHost.Name = "LblHost";
            LblHost.Size = new Size(69, 20);
            LblHost.TabIndex = 0;
            LblHost.Text = "Host / IP:";
            // 
            // TxtHost
            // 
            TxtHost.Font = new Font("Segoe UI", 9F);
            TxtHost.Location = new Point(82, 16);
            TxtHost.Margin = new Padding(3, 4, 3, 4);
            TxtHost.Name = "TxtHost";
            TxtHost.Size = new Size(159, 27);
            TxtHost.TabIndex = 1;
            TxtHost.Text = "127.0.0.1";
            // 
            // LblPuerto
            // 
            LblPuerto.AutoSize = true;
            LblPuerto.Font = new Font("Segoe UI", 9F);
            LblPuerto.ForeColor = SystemColors.ControlText;
            LblPuerto.Location = new Point(256, 21);
            LblPuerto.Name = "LblPuerto";
            LblPuerto.Size = new Size(55, 20);
            LblPuerto.TabIndex = 2;
            LblPuerto.Text = "Puerto:";
            // 
            // CmbPuerto
            // 
            CmbPuerto.Font = new Font("Segoe UI", 9F);
            CmbPuerto.Items.AddRange(new object[] { "2575", "6661", "8000", "8080" });
            CmbPuerto.Location = new Point(317, 16);
            CmbPuerto.Margin = new Padding(3, 4, 3, 4);
            CmbPuerto.Name = "CmbPuerto";
            CmbPuerto.Size = new Size(102, 28);
            CmbPuerto.TabIndex = 3;
            CmbPuerto.Text = "2575";
            // 
            // BtnConectar
            // 
            BtnConectar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnConectar.Location = new Point(437, 13);
            BtnConectar.Margin = new Padding(3, 4, 3, 4);
            BtnConectar.Name = "BtnConectar";
            BtnConectar.Size = new Size(103, 40);
            BtnConectar.TabIndex = 4;
            BtnConectar.Text = "Conectar";
            BtnConectar.UseVisualStyleBackColor = true;
            BtnConectar.Click += BtnConectar_Click;
            // 
            // BtnDesconectar
            // 
            BtnDesconectar.Enabled = false;
            BtnDesconectar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnDesconectar.Location = new Point(549, 13);
            BtnDesconectar.Margin = new Padding(3, 4, 3, 4);
            BtnDesconectar.Name = "BtnDesconectar";
            BtnDesconectar.Size = new Size(114, 40);
            BtnDesconectar.TabIndex = 5;
            BtnDesconectar.Text = "Desconectar";
            BtnDesconectar.UseVisualStyleBackColor = true;
            BtnDesconectar.Click += BtnDesconectar_Click;
            // 
            // LblEstado
            // 
            LblEstado.AutoSize = true;
            LblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LblEstado.ForeColor = Color.DarkRed;
            LblEstado.Location = new Point(681, 21);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(136, 23);
            LblEstado.TabIndex = 6;
            LblEstado.Text = "● Desconectado";
            // 
            // PnlContent
            // 
            PnlContent.BackColor = SystemColors.Control;
            PnlContent.ColumnCount = 2;
            PnlContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            PnlContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            PnlContent.Controls.Add(PnlSend, 0, 0);
            PnlContent.Controls.Add(rightLayout, 1, 0);
            PnlContent.Dock = DockStyle.Fill;
            PnlContent.Location = new Point(0, 69);
            PnlContent.Margin = new Padding(3, 4, 3, 4);
            PnlContent.Name = "PnlContent";
            PnlContent.Padding = new Padding(9, 11, 9, 11);
            PnlContent.RowCount = 1;
            PnlContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            PnlContent.Size = new Size(1257, 758);
            PnlContent.TabIndex = 0;
            // 
            // PnlSend
            // 
            PnlSend.BackColor = SystemColors.Control;
            PnlSend.Controls.Add(TxtMensajeEnvio);
            PnlSend.Controls.Add(LblMensaje);
            PnlSend.Controls.Add(BtnEnviar);
            PnlSend.Dock = DockStyle.Fill;
            PnlSend.Location = new Point(12, 15);
            PnlSend.Margin = new Padding(3, 4, 3, 4);
            PnlSend.Name = "PnlSend";
            PnlSend.Padding = new Padding(5);
            PnlSend.Size = new Size(613, 728);
            PnlSend.TabIndex = 0;
            // 
            // TxtMensajeEnvio
            // 
            TxtMensajeEnvio.BackColor = SystemColors.Window;
            TxtMensajeEnvio.BorderStyle = BorderStyle.FixedSingle;
            TxtMensajeEnvio.Dock = DockStyle.Fill;
            TxtMensajeEnvio.Font = new Font("Consolas", 9.5F);
            TxtMensajeEnvio.ForeColor = SystemColors.WindowText;
            TxtMensajeEnvio.Location = new Point(5, 34);
            TxtMensajeEnvio.Margin = new Padding(3, 4, 3, 4);
            TxtMensajeEnvio.Name = "TxtMensajeEnvio";
            TxtMensajeEnvio.Size = new Size(603, 644);
            TxtMensajeEnvio.TabIndex = 0;
            TxtMensajeEnvio.Text = "";
            TxtMensajeEnvio.Enter += TxtMensajeEnvio_Enter;
            TxtMensajeEnvio.Leave += TxtMensajeEnvio_Leave;
            // 
            // LblMensaje
            // 
            LblMensaje.Dock = DockStyle.Top;
            LblMensaje.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblMensaje.ForeColor = SystemColors.ControlText;
            LblMensaje.Location = new Point(5, 5);
            LblMensaje.Name = "LblMensaje";
            LblMensaje.Size = new Size(603, 29);
            LblMensaje.TabIndex = 1;
            LblMensaje.Text = "Mensaje HL7 a enviar:";
            // 
            // BtnEnviar
            // 
            BtnEnviar.Dock = DockStyle.Bottom;
            BtnEnviar.Enabled = false;
            BtnEnviar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            BtnEnviar.Location = new Point(5, 678);
            BtnEnviar.Margin = new Padding(3, 4, 3, 4);
            BtnEnviar.Name = "BtnEnviar";
            BtnEnviar.Size = new Size(603, 45);
            BtnEnviar.TabIndex = 2;
            BtnEnviar.Text = "▶  Enviar mensaje";
            BtnEnviar.UseVisualStyleBackColor = true;
            BtnEnviar.Click += BtnEnviar_Click;
            // 
            // rightLayout
            // 
            rightLayout.BackColor = SystemColors.Control;
            rightLayout.ColumnCount = 1;
            rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rightLayout.Controls.Add(PnlRecv, 0, 0);
            rightLayout.Controls.Add(PnlLog, 0, 1);
            rightLayout.Dock = DockStyle.Fill;
            rightLayout.Location = new Point(631, 15);
            rightLayout.Margin = new Padding(3, 4, 3, 4);
            rightLayout.Name = "rightLayout";
            rightLayout.RowCount = 2;
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            rightLayout.Size = new Size(614, 728);
            rightLayout.TabIndex = 1;
            // 
            // PnlRecv
            // 
            PnlRecv.BackColor = SystemColors.Control;
            PnlRecv.Controls.Add(TxtRespuesta);
            PnlRecv.Controls.Add(LblRespuesta);
            PnlRecv.Dock = DockStyle.Fill;
            PnlRecv.Location = new Point(3, 4);
            PnlRecv.Margin = new Padding(3, 4, 3, 4);
            PnlRecv.Name = "PnlRecv";
            PnlRecv.Padding = new Padding(5);
            PnlRecv.Size = new Size(608, 392);
            PnlRecv.TabIndex = 0;
            // 
            // TxtRespuesta
            // 
            TxtRespuesta.BackColor = SystemColors.Window;
            TxtRespuesta.BorderStyle = BorderStyle.FixedSingle;
            TxtRespuesta.Dock = DockStyle.Fill;
            TxtRespuesta.Font = new Font("Consolas", 9.5F);
            TxtRespuesta.ForeColor = SystemColors.WindowText;
            TxtRespuesta.Location = new Point(5, 34);
            TxtRespuesta.Margin = new Padding(3, 4, 3, 4);
            TxtRespuesta.Name = "TxtRespuesta";
            TxtRespuesta.ReadOnly = true;
            TxtRespuesta.Size = new Size(598, 353);
            TxtRespuesta.TabIndex = 0;
            TxtRespuesta.Text = "";
            // 
            // LblRespuesta
            // 
            LblRespuesta.BackColor = SystemColors.Control;
            LblRespuesta.Dock = DockStyle.Top;
            LblRespuesta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblRespuesta.ForeColor = SystemColors.ControlText;
            LblRespuesta.Location = new Point(5, 5);
            LblRespuesta.Name = "LblRespuesta";
            LblRespuesta.Size = new Size(598, 29);
            LblRespuesta.TabIndex = 1;
            LblRespuesta.Text = "Respuesta / ACK recibido:";
            // 
            // PnlLog
            // 
            PnlLog.BackColor = SystemColors.Control;
            PnlLog.Controls.Add(TxtHistorial);
            PnlLog.Controls.Add(LblHistorial);
            PnlLog.Dock = DockStyle.Fill;
            PnlLog.Location = new Point(3, 404);
            PnlLog.Margin = new Padding(3, 4, 3, 4);
            PnlLog.Name = "PnlLog";
            PnlLog.Padding = new Padding(5);
            PnlLog.Size = new Size(608, 320);
            PnlLog.TabIndex = 1;
            // 
            // TxtHistorial
            // 
            TxtHistorial.BackColor = SystemColors.Window;
            TxtHistorial.BorderStyle = BorderStyle.FixedSingle;
            TxtHistorial.Dock = DockStyle.Fill;
            TxtHistorial.Font = new Font("Consolas", 8.5F);
            TxtHistorial.ForeColor = SystemColors.WindowText;
            TxtHistorial.Location = new Point(5, 34);
            TxtHistorial.Margin = new Padding(3, 4, 3, 4);
            TxtHistorial.Name = "TxtHistorial";
            TxtHistorial.ReadOnly = true;
            TxtHistorial.Size = new Size(598, 281);
            TxtHistorial.TabIndex = 0;
            TxtHistorial.Text = "";
            // 
            // LblHistorial
            // 
            LblHistorial.BackColor = SystemColors.Control;
            LblHistorial.Dock = DockStyle.Top;
            LblHistorial.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LblHistorial.ForeColor = SystemColors.ControlText;
            LblHistorial.Location = new Point(5, 5);
            LblHistorial.Name = "LblHistorial";
            LblHistorial.Size = new Size(598, 29);
            LblHistorial.TabIndex = 1;
            LblHistorial.Text = "Historial de acciones:";
            // 
            // Form_Principal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1257, 827);
            Controls.Add(PnlContent);
            Controls.Add(PnlTop);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(969, 651);
            Name = "Form_Principal";
            Text = "Tester HL7 TCP/IP";
            Load += Form_Principal_Load;
            PnlTop.ResumeLayout(false);
            PnlTop.PerformLayout();
            PnlContent.ResumeLayout(false);
            PnlSend.ResumeLayout(false);
            rightLayout.ResumeLayout(false);
            PnlRecv.ResumeLayout(false);
            PnlLog.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // ── Campos de controles ──────────────────────────────────────────────────
        private Panel         PnlTop;
        private Label         LblHost;
        private TextBox       TxtHost;
        private Label         LblPuerto;
        private ComboBox      CmbPuerto;
        private Button        BtnConectar;
        private Button        BtnDesconectar;
        private Label         LblEstado;

        private TableLayoutPanel PnlContent;

        private Panel         PnlSend;
        private Label         LblMensaje;
        private RichTextBox   TxtMensajeEnvio;
        private Button        BtnEnviar;

        private Panel         PnlRecv;
        private Label         LblRespuesta;
        private RichTextBox   TxtRespuesta;

        private Panel         PnlLog;
        private Label         LblHistorial;
        private RichTextBox   TxtHistorial;
        private TableLayoutPanel rightLayout;
    }
}
