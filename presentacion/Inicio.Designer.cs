namespace presentacion
{
    partial class Inicio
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
            this.btnApps = new System.Windows.Forms.Button();
            this.btnProgramadores = new System.Windows.Forms.Button();
            this.btnSolicitudes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnApps
            // 
            this.btnApps.Location = new System.Drawing.Point(73, 68);
            this.btnApps.Name = "btnApps";
            this.btnApps.Size = new System.Drawing.Size(138, 93);
            this.btnApps.TabIndex = 0;
            this.btnApps.Text = "Apps";
            this.btnApps.UseVisualStyleBackColor = true;
            this.btnApps.Click += new System.EventHandler(this.btnApps_Click);
            // 
            // btnProgramadores
            // 
            this.btnProgramadores.Location = new System.Drawing.Point(73, 192);
            this.btnProgramadores.Name = "btnProgramadores";
            this.btnProgramadores.Size = new System.Drawing.Size(138, 114);
            this.btnProgramadores.TabIndex = 1;
            this.btnProgramadores.Text = "Programadores";
            this.btnProgramadores.UseVisualStyleBackColor = true;
            this.btnProgramadores.Click += new System.EventHandler(this.btnProgramadores_Click);
            // 
            // btnSolicitudes
            // 
            this.btnSolicitudes.Location = new System.Drawing.Point(73, 336);
            this.btnSolicitudes.Name = "btnSolicitudes";
            this.btnSolicitudes.Size = new System.Drawing.Size(138, 93);
            this.btnSolicitudes.TabIndex = 2;
            this.btnSolicitudes.Text = "Solicitudes";
            this.btnSolicitudes.UseVisualStyleBackColor = true;
            this.btnSolicitudes.Click += new System.EventHandler(this.btnSolicitudes_Click);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(270, 620);
            this.Controls.Add(this.btnSolicitudes);
            this.Controls.Add(this.btnProgramadores);
            this.Controls.Add(this.btnApps);
            this.Name = "Inicio";
            this.Text = "Inicio";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnApps;
        private System.Windows.Forms.Button btnProgramadores;
        private System.Windows.Forms.Button btnSolicitudes;
    }
}

