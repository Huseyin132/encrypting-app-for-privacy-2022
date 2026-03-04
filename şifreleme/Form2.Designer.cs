
namespace şifreleme
{
    partial class Form2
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
            this.rbtnYol3 = new System.Windows.Forms.RadioButton();
            this.rbtnYol2 = new System.Windows.Forms.RadioButton();
            this.rbtnYol1 = new System.Windows.Forms.RadioButton();
            this.btnSave = new System.Windows.Forms.Button();
            this.rtbxYazılacak = new System.Windows.Forms.RichTextBox();
            this.tbxSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblName = new System.Windows.Forms.Label();
            this.tbxFileName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // rbtnYol3
            // 
            this.rbtnYol3.AutoSize = true;
            this.rbtnYol3.Location = new System.Drawing.Point(713, 68);
            this.rbtnYol3.Name = "rbtnYol3";
            this.rbtnYol3.Size = new System.Drawing.Size(61, 21);
            this.rbtnYol3.TabIndex = 7;
            this.rbtnYol3.TabStop = true;
            this.rbtnYol3.Text = "Yol 3";
            this.rbtnYol3.UseVisualStyleBackColor = true;
            // 
            // rbtnYol2
            // 
            this.rbtnYol2.AutoSize = true;
            this.rbtnYol2.Location = new System.Drawing.Point(713, 40);
            this.rbtnYol2.Name = "rbtnYol2";
            this.rbtnYol2.Size = new System.Drawing.Size(61, 21);
            this.rbtnYol2.TabIndex = 6;
            this.rbtnYol2.TabStop = true;
            this.rbtnYol2.Text = "Yol 2";
            this.rbtnYol2.UseVisualStyleBackColor = true;
            // 
            // rbtnYol1
            // 
            this.rbtnYol1.AutoSize = true;
            this.rbtnYol1.Location = new System.Drawing.Point(713, 13);
            this.rbtnYol1.Name = "rbtnYol1";
            this.rbtnYol1.Size = new System.Drawing.Size(61, 21);
            this.rbtnYol1.TabIndex = 5;
            this.rbtnYol1.TabStop = true;
            this.rbtnYol1.Text = "Yol 1";
            this.rbtnYol1.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(713, 95);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 33);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // rtbxYazılacak
            // 
            this.rtbxYazılacak.Location = new System.Drawing.Point(12, 40);
            this.rtbxYazılacak.Name = "rtbxYazılacak";
            this.rtbxYazılacak.Size = new System.Drawing.Size(676, 164);
            this.rtbxYazılacak.TabIndex = 8;
            this.rtbxYazılacak.Text = "";
            // 
            // tbxSifre
            // 
            this.tbxSifre.Location = new System.Drawing.Point(64, 12);
            this.tbxSifre.Name = "tbxSifre";
            this.tbxSifre.Size = new System.Drawing.Size(624, 22);
            this.tbxSifre.TabIndex = 9;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(13, 12);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(45, 17);
            this.lblSifre.TabIndex = 10;
            this.lblSifre.Text = "Şifre :";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(13, 210);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(32, 17);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "isim";
            // 
            // tbxFileName
            // 
            this.tbxFileName.Location = new System.Drawing.Point(64, 210);
            this.tbxFileName.Name = "tbxFileName";
            this.tbxFileName.Size = new System.Drawing.Size(624, 22);
            this.tbxFileName.TabIndex = 11;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 267);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.tbxFileName);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.tbxSifre);
            this.Controls.Add(this.rtbxYazılacak);
            this.Controls.Add(this.rbtnYol3);
            this.Controls.Add(this.rbtnYol2);
            this.Controls.Add(this.rbtnYol1);
            this.Controls.Add(this.btnSave);
            this.Name = "Form2";
            this.Text = "Form2";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form2_FormClosed);
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbtnYol3;
        private System.Windows.Forms.RadioButton rbtnYol2;
        private System.Windows.Forms.RadioButton rbtnYol1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.RichTextBox rtbxYazılacak;
        private System.Windows.Forms.TextBox tbxSifre;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox tbxFileName;
    }
}