namespace presentacion
{
    partial class Programadores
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
            this.dgvLeerProgramadores = new System.Windows.Forms.DataGridView();
            this.btnLeerProgramadores = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeerProgramadores)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLeerProgramadores
            // 
            this.dgvLeerProgramadores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLeerProgramadores.Location = new System.Drawing.Point(30, 97);
            this.dgvLeerProgramadores.Name = "dgvLeerProgramadores";
            this.dgvLeerProgramadores.RowHeadersWidth = 51;
            this.dgvLeerProgramadores.RowTemplate.Height = 24;
            this.dgvLeerProgramadores.Size = new System.Drawing.Size(856, 211);
            this.dgvLeerProgramadores.TabIndex = 0;
            // 
            // btnLeerProgramadores
            // 
            this.btnLeerProgramadores.Location = new System.Drawing.Point(30, 25);
            this.btnLeerProgramadores.Name = "btnLeerProgramadores";
            this.btnLeerProgramadores.Size = new System.Drawing.Size(856, 66);
            this.btnLeerProgramadores.TabIndex = 1;
            this.btnLeerProgramadores.Text = "Leer Programadores";
            this.btnLeerProgramadores.UseVisualStyleBackColor = true;
            this.btnLeerProgramadores.Click += new System.EventHandler(this.btnLeerProgramadores_Click);
            // 
            // Programadores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(922, 341);
            this.Controls.Add(this.btnLeerProgramadores);
            this.Controls.Add(this.dgvLeerProgramadores);
            this.Name = "Programadores";
            this.Text = "Programadores";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeerProgramadores)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLeerProgramadores;
        private System.Windows.Forms.Button btnLeerProgramadores;
    }
}