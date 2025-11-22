namespace presentacion
{
    partial class Apps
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
            this.dgvLeerApps = new System.Windows.Forms.DataGridView();
            this.btnLeerApps = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeerApps)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLeerApps
            // 
            this.dgvLeerApps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLeerApps.Location = new System.Drawing.Point(30, 78);
            this.dgvLeerApps.Name = "dgvLeerApps";
            this.dgvLeerApps.RowHeadersWidth = 51;
            this.dgvLeerApps.RowTemplate.Height = 24;
            this.dgvLeerApps.Size = new System.Drawing.Size(852, 208);
            this.dgvLeerApps.TabIndex = 0;
            // 
            // btnLeerApps
            // 
            this.btnLeerApps.Location = new System.Drawing.Point(30, 24);
            this.btnLeerApps.Name = "btnLeerApps";
            this.btnLeerApps.Size = new System.Drawing.Size(852, 48);
            this.btnLeerApps.TabIndex = 1;
            this.btnLeerApps.Text = "Leer Apps";
            this.btnLeerApps.UseVisualStyleBackColor = true;
            this.btnLeerApps.Click += new System.EventHandler(this.btnLeerApps_Click);
            // 
            // Apps
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 331);
            this.Controls.Add(this.btnLeerApps);
            this.Controls.Add(this.dgvLeerApps);
            this.Name = "Apps";
            this.Text = "Apps";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeerApps)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLeerApps;
        private System.Windows.Forms.Button btnLeerApps;
    }
}