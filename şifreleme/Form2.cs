using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace şifreleme
{
    public partial class Form2 : Form
    {
        
        public Form2()
        {
           
        }
       
        private void Form2_Load(object sender, EventArgs e)
        {
            tbxSifre.Text =Data.okunanSifre ;
            rtbxYazılacak.Text = Data.okunan;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save1();
        }

        private void Save1()
        {
            saveFileDialog1.FileName = tbxFileName.Text;//"kayıt dosyası.txt";
            saveFileDialog1.ShowDialog();
            if (rbtnYol1.Enabled==true) { Data.Write1((Application.StartupPath + "\\" + tbxFileName.Text + ".txt"), rtbxYazılacak.Text, tbxSifre.Text); }
            else if (rbtnYol2.Enabled == true)
            {
                Data.Write2((Application.StartupPath + "\\" + tbxFileName.Text + ".txt"), rtbxYazılacak.Text, tbxSifre.Text);
            }
            else if (rbtnYol3.Enabled == true)
            {
                Data.Write1((Application.StartupPath + "\\" + tbxFileName.Text + ".txt"), rtbxYazılacak.Text, tbxSifre.Text);
            }
            Data.Write3((Application.StartupPath + "\\" + tbxFileName.Text + ".txt"), rtbxYazılacak.Text, tbxSifre.Text);

        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }
    }
}
