using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace şifreleme
{
    public partial class Form1 : Form
    {
        string sifre,path;
        bool DosyaOkunduMu=false;  bool IlkSifreGirildiMi = false;
        public Form1()        {            InitializeComponent();}
        void yeniFormAc()
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.ShowDialog();
            this.Show();
        }
        
        private void BtnGiris_Click(object sender, EventArgs e)
        {
            if (!IlkSifreGirildiMi)
            {
                if (tbxSifre.Text =="2006") 
                {
                    IlkSifreGirildiMi = true;
                    btnFileRead.Show();
                    btnYeniFile.Show();
                    rbtnYol1.Show();
                    rbtnYol2.Show();
                    rbtnYol3.Show();
                }
                else { MessageBox.Show("şifre yanlış"); }
            }//ilk şifernin girilmesi
            else
            {

                if (DosyaOkunduMu)
                {


                    sifre = Data.okunanSifre;
                    if (tbxSifre.Text == sifre && sifre.Trim() != "") { yeniFormAc(); }
                    else if (sifre == "") { MessageBox.Show("henüz dosya yazılmadı"); }
                    else
                    {
                        MessageBox.Show("şifre yanlış");
                    }
                }
                else
                {
                    MessageBox.Show("Henüz kullanılacak txt dosyasını seçmediniz");
                }
            }
        }
        private void btnFileRead_Click(object sender, EventArgs e){           openFileDialog1.ShowDialog();}
        private void openFileDialog1_FileOk(object sender, CancelEventArgs e){
            path = openFileDialog1.FileName;
            if (rbtnYol1.Enabled==true)            {                Data.Read1(path);}
            else if(rbtnYol2.Enabled == true)            { Data.Read2(path); }
            else if (rbtnYol3.Enabled == true)         {           Data.Read3(path); }
            else { MessageBox.Show("hangi yol ile okunacağını seçiniz,","Uyarı"); }
            
            DosyaOkunduMu = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            rbtnYol1.Hide();
            rbtnYol2.Hide();
            rbtnYol3.Hide();
            btnFileRead.Hide();
            btnYeniFile.Hide();
            IlkSifreGirildiMi = false;
        }

        private void lblSifre_Click(object sender, EventArgs e)
        {

        }

        private void btnYeniFile_Click(object sender, EventArgs e) {            yeniFormAc();}
    }
}