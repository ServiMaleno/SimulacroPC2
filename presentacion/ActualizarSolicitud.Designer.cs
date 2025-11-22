namespace presentacion
{
    partial class ActualizarSolicitud
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtSolicitudId = new System.Windows.Forms.TextBox();
            this.cmbApps = new System.Windows.Forms.ComboBox();
            this.cmbProgramadores = new System.Windows.Forms.ComboBox();
            this.cmbTipoSolicitud = new System.Windows.Forms.ComboBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.dtpHora = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnActualizarSolicitud = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSolicitudId
            // 
            this.txtSolicitudId.Location = new System.Drawing.Point(121, 33);
            this.txtSolicitudId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSolicitudId.Name = "txtSolicitudId";
            this.txtSolicitudId.ReadOnly = true;
            this.txtSolicitudId.Size = new System.Drawing.Size(132, 22);
            this.txtSolicitudId.TabIndex = 0;
            // 
            // cmbApps
            // 
            this.cmbApps.FormattingEnabled = true;
            this.cmbApps.Location = new System.Drawing.Point(120, 192);
            this.cmbApps.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbApps.Name = "cmbApps";
            this.cmbApps.Size = new System.Drawing.Size(160, 24);
            this.cmbApps.TabIndex = 1;
            // 
            // cmbProgramadores
            // 
            this.cmbProgramadores.FormattingEnabled = true;
            this.cmbProgramadores.Location = new System.Drawing.Point(121, 160);
            this.cmbProgramadores.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbProgramadores.Name = "cmbProgramadores";
            this.cmbProgramadores.Size = new System.Drawing.Size(160, 24);
            this.cmbProgramadores.TabIndex = 2;
            // 
            // cmbTipoSolicitud
            // 
            this.cmbTipoSolicitud.FormattingEnabled = true;
            this.cmbTipoSolicitud.Items.AddRange(new object[] {
            "Desarrollo",
            "Actualización",
            "Corrección de errores",
            "Migración"});
            this.cmbTipoSolicitud.Location = new System.Drawing.Point(121, 63);
            this.cmbTipoSolicitud.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbTipoSolicitud.Name = "cmbTipoSolicitud";
            this.cmbTipoSolicitud.Size = new System.Drawing.Size(160, 24);
            this.cmbTipoSolicitud.TabIndex = 3;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(120, 97);
            this.dtpFecha.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(160, 22);
            this.dtpFecha.TabIndex = 4;
            // 
            // dtpHora
            // 
            this.dtpHora.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpHora.Location = new System.Drawing.Point(120, 127);
            this.dtpHora.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpHora.Name = "dtpHora";
            this.dtpHora.ShowUpDown = true;
            this.dtpHora.Size = new System.Drawing.Size(160, 22);
            this.dtpHora.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 33);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Solicitud ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 195);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "App";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 160);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Programador";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 66);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Tipo Solicitud";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 102);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Fecha";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 133);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Hora";
            // 
            // btnActualizarSolicitud
            // 
            this.btnActualizarSolicitud.Location = new System.Drawing.Point(73, 241);
            this.btnActualizarSolicitud.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnActualizarSolicitud.Name = "btnActualizarSolicitud";
            this.btnActualizarSolicitud.Size = new System.Drawing.Size(180, 28);
            this.btnActualizarSolicitud.TabIndex = 12;
            this.btnActualizarSolicitud.Text = "Actualizar Solicitud";
            this.btnActualizarSolicitud.UseVisualStyleBackColor = true;
            this.btnActualizarSolicitud.Click += new System.EventHandler(this.btnActualizarSolicitud_Click);
            // 
            // ActualizarSolicitud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(317, 288);
            this.Controls.Add(this.btnActualizarSolicitud);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpHora);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.cmbTipoSolicitud);
            this.Controls.Add(this.cmbProgramadores);
            this.Controls.Add(this.cmbApps);
            this.Controls.Add(this.txtSolicitudId);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ActualizarSolicitud";
            this.Text = "ActualizarSolicitud";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSolicitudId;
        private System.Windows.Forms.ComboBox cmbApps;
        private System.Windows.Forms.ComboBox cmbProgramadores;
        private System.Windows.Forms.ComboBox cmbTipoSolicitud;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.DateTimePicker dtpHora;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnActualizarSolicitud;
    }
}