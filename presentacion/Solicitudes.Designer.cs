namespace presentacion
{
    partial class Solicitudes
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
            this.dgvListaSolicitudes = new System.Windows.Forms.DataGridView();
            this.cmbTipoSolicitud = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpFechaSolicitud = new System.Windows.Forms.DateTimePicker();
            this.dtpHoraSolicitud = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbProgramadores = new System.Windows.Forms.ComboBox();
            this.cmbApps = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCrearSolicitud = new System.Windows.Forms.Button();
            this.btnEliminarSolicitud = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnAtenderSolicitud = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaSolicitudes)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListaSolicitudes
            // 
            this.dgvListaSolicitudes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListaSolicitudes.Location = new System.Drawing.Point(12, 64);
            this.dgvListaSolicitudes.Name = "dgvListaSolicitudes";
            this.dgvListaSolicitudes.RowHeadersWidth = 51;
            this.dgvListaSolicitudes.RowTemplate.Height = 24;
            this.dgvListaSolicitudes.Size = new System.Drawing.Size(1218, 251);
            this.dgvListaSolicitudes.TabIndex = 0;
            // 
            // cmbTipoSolicitud
            // 
            this.cmbTipoSolicitud.FormattingEnabled = true;
            this.cmbTipoSolicitud.Items.AddRange(new object[] {
            "Desarrollo",
            "Actualización",
            "Corrección de errores",
            "Migración"});
            this.cmbTipoSolicitud.Location = new System.Drawing.Point(53, 31);
            this.cmbTipoSolicitud.Name = "cmbTipoSolicitud";
            this.cmbTipoSolicitud.Size = new System.Drawing.Size(163, 24);
            this.cmbTipoSolicitud.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tipo";
            // 
            // dtpFechaSolicitud
            // 
            this.dtpFechaSolicitud.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaSolicitud.Location = new System.Drawing.Point(313, 32);
            this.dtpFechaSolicitud.Name = "dtpFechaSolicitud";
            this.dtpFechaSolicitud.Size = new System.Drawing.Size(117, 22);
            this.dtpFechaSolicitud.TabIndex = 3;
            // 
            // dtpHoraSolicitud
            // 
            this.dtpHoraSolicitud.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpHoraSolicitud.Location = new System.Drawing.Point(436, 32);
            this.dtpHoraSolicitud.Name = "dtpHoraSolicitud";
            this.dtpHoraSolicitud.ShowUpDown = true;
            this.dtpHoraSolicitud.Size = new System.Drawing.Size(109, 22);
            this.dtpHoraSolicitud.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(222, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Fecha y hora";
            // 
            // cmbProgramadores
            // 
            this.cmbProgramadores.FormattingEnabled = true;
            this.cmbProgramadores.Location = new System.Drawing.Point(656, 31);
            this.cmbProgramadores.Name = "cmbProgramadores";
            this.cmbProgramadores.Size = new System.Drawing.Size(159, 24);
            this.cmbProgramadores.TabIndex = 6;
            // 
            // cmbApps
            // 
            this.cmbApps.FormattingEnabled = true;
            this.cmbApps.Location = new System.Drawing.Point(859, 31);
            this.cmbApps.Name = "cmbApps";
            this.cmbApps.Size = new System.Drawing.Size(141, 24);
            this.cmbApps.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(563, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Programador";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(821, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "App";
            // 
            // btnCrearSolicitud
            // 
            this.btnCrearSolicitud.Location = new System.Drawing.Point(1006, 28);
            this.btnCrearSolicitud.Name = "btnCrearSolicitud";
            this.btnCrearSolicitud.Size = new System.Drawing.Size(109, 30);
            this.btnCrearSolicitud.TabIndex = 10;
            this.btnCrearSolicitud.Text = "Crear";
            this.btnCrearSolicitud.UseVisualStyleBackColor = true;
            this.btnCrearSolicitud.Click += new System.EventHandler(this.btnCrearSolicitud_Click);
            // 
            // btnEliminarSolicitud
            // 
            this.btnEliminarSolicitud.Location = new System.Drawing.Point(1121, 28);
            this.btnEliminarSolicitud.Name = "btnEliminarSolicitud";
            this.btnEliminarSolicitud.Size = new System.Drawing.Size(109, 30);
            this.btnEliminarSolicitud.TabIndex = 11;
            this.btnEliminarSolicitud.Text = "Eliminar";
            this.btnEliminarSolicitud.UseVisualStyleBackColor = true;
            this.btnEliminarSolicitud.Click += new System.EventHandler(this.btnEliminarSolicitud_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(1006, 321);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(109, 31);
            this.btnActualizar.TabIndex = 12;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnAtenderSolicitud
            // 
            this.btnAtenderSolicitud.Location = new System.Drawing.Point(1121, 321);
            this.btnAtenderSolicitud.Name = "btnAtenderSolicitud";
            this.btnAtenderSolicitud.Size = new System.Drawing.Size(109, 31);
            this.btnAtenderSolicitud.TabIndex = 13;
            this.btnAtenderSolicitud.Text = "Atender";
            this.btnAtenderSolicitud.UseVisualStyleBackColor = true;
            this.btnAtenderSolicitud.Click += new System.EventHandler(this.btnAtenderSolicitud_Click);
            // 
            // Solicitudes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1242, 362);
            this.Controls.Add(this.btnAtenderSolicitud);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnEliminarSolicitud);
            this.Controls.Add(this.btnCrearSolicitud);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbApps);
            this.Controls.Add(this.cmbProgramadores);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpHoraSolicitud);
            this.Controls.Add(this.dtpFechaSolicitud);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbTipoSolicitud);
            this.Controls.Add(this.dgvListaSolicitudes);
            this.Name = "Solicitudes";
            this.Text = "Solicitudes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaSolicitudes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListaSolicitudes;
        private System.Windows.Forms.ComboBox cmbTipoSolicitud;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFechaSolicitud;
        private System.Windows.Forms.DateTimePicker dtpHoraSolicitud;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbProgramadores;
        private System.Windows.Forms.ComboBox cmbApps;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCrearSolicitud;
        private System.Windows.Forms.Button btnEliminarSolicitud;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnAtenderSolicitud;
    }
}