
namespace şifreleme
{
    partial class Form1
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
            this.BtnGiris = new System.Windows.Forms.Button();
            this.tbxSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.btnFileRead = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnYeniFile = new System.Windows.Forms.Button();
            this.rbtnYol3 = new System.Windows.Forms.RadioButton();
            this.rbtnYol2 = new System.Windows.Forms.RadioButton();
            this.rbtnYol1 = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // BtnGiris
            // 
            this.BtnGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnGiris.Location = new System.Drawing.Point(159, 10);
            this.BtnGiris.Name = "BtnGiris";
            this.BtnGiris.Size = new System.Drawing.Size(75, 27);
            this.BtnGiris.TabIndex = 0;
            this.BtnGiris.Text = "Giriş";
            this.BtnGiris.UseVisualStyleBackColor = true;
            this.BtnGiris.Click += new System.EventHandler(this.BtnGiris_Click);
            // 
            // tbxSifre
            // 
            this.tbxSifre.Location = new System.Drawing.Point(53, 10);
            this.tbxSifre.Name = "tbxSifre";
            this.tbxSifre.Size = new System.Drawing.Size(100, 22);
            this.tbxSifre.TabIndex = 1;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(12, 20);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(35, 17);
            this.lblSifre.TabIndex = 2;
            this.lblSifre.Text = "şifre";
            this.lblSifre.Click += new System.EventHandler(this.lblSifre_Click);
            // 
            // btnFileRead
            // 
            this.btnFileRead.Location = new System.Drawing.Point(326, 10);
            this.btnFileRead.Name = "btnFileRead";
            this.btnFileRead.Size = new System.Drawing.Size(123, 27);
            this.btnFileRead.TabIndex = 5;
            this.btnFileRead.Text = "dosyayı oku";
            this.btnFileRead.UseVisualStyleBackColor = true;
            this.btnFileRead.Click += new System.EventHandler(this.btnFileRead_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // btnYeniFile
            // 
            this.btnYeniFile.Location = new System.Drawing.Point(159, 43);
            this.btnYeniFile.Name = "btnYeniFile";
            this.btnYeniFile.Size = new System.Drawing.Size(50, 27);
            this.btnYeniFile.TabIndex = 6;
            this.btnYeniFile.Text = "Yeni";
            this.btnYeniFile.UseVisualStyleBackColor = true;
            this.btnYeniFile.Click += new System.EventHandler(this.btnYeniFile_Click);
            // 
            // rbtnYol3
            // 
            this.rbtnYol3.AutoSize = true;
            this.rbtnYol3.Location = new System.Drawing.Point(259, 65);
            this.rbtnYol3.Name = "rbtnYol3";
            this.rbtnYol3.Size = new System.Drawing.Size(61, 21);
            this.rbtnYol3.TabIndex = 10;
            this.rbtnYol3.TabStop = true;
            this.rbtnYol3.Text = "Yol 3";
            this.rbtnYol3.UseVisualStyleBackColor = true;
            // 
            // rbtnYol2
            // 
            this.rbtnYol2.AutoSize = true;
            this.rbtnYol2.Location = new System.Drawing.Point(259, 37);
            this.rbtnYol2.Name = "rbtnYol2";
            this.rbtnYol2.Size = new System.Drawing.Size(61, 21);
            this.rbtnYol2.TabIndex = 9;
            this.rbtnYol2.TabStop = true;
            this.rbtnYol2.Text = "Yol 2";
            this.rbtnYol2.UseVisualStyleBackColor = true;
            // 
            // rbtnYol1
            // 
            this.rbtnYol1.AutoSize = true;
            this.rbtnYol1.Location = new System.Drawing.Point(259, 10);
            this.rbtnYol1.Name = "rbtnYol1";
            this.rbtnYol1.Size = new System.Drawing.Size(61, 21);
            this.rbtnYol1.TabIndex = 8;
            this.rbtnYol1.TabStop = true;
            this.rbtnYol1.Text = "Yol 1";
            this.rbtnYol1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AcceptButton = this.BtnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 130);
            this.Controls.Add(this.rbtnYol3);
            this.Controls.Add(this.rbtnYol2);
            this.Controls.Add(this.rbtnYol1);
            this.Controls.Add(this.btnYeniFile);
            this.Controls.Add(this.btnFileRead);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.tbxSifre);
            this.Controls.Add(this.BtnGiris);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnGiris;
        private System.Windows.Forms.TextBox tbxSifre;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.Button btnFileRead;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnYeniFile;
        private System.Windows.Forms.RadioButton rbtnYol3;
        private System.Windows.Forms.RadioButton rbtnYol2;
        private System.Windows.Forms.RadioButton rbtnYol1;
    }
}

