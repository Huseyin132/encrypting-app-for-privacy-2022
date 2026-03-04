using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace şifreleme
{
    class Data
    {
        static public string okunan, okunanSifre; 
        static Dictionary<char, char> Dc = new Dictionary<char, char>();
        static Dictionary<char, char> Dc2 = new Dictionary<char, char>();

        public static void yaz(string path,string yazılacak)
        {
            FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine(yazılacak);

            sw.Flush();
            fs.Close();
            //sw.Close();
        }
        public static string oku(string path)
        {
            string okunanSifreli=null;
            if (File.Exists(path))// dosya var mı
            {
                FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                okunanSifreli = sr.ReadLine();
               
                okunanSifreli = sr.ReadLine();
                while (okunanSifreli != null)
                {
                   
                    
                    okunanSifreli = sr.ReadLine();
                }
                sr.Close();
                fs.Close();

            }
            else { System.Windows.Forms.MessageBox.Show("Dosya yok"); }
            return okunanSifreli;
        }
        public static void Read1(string path)
        {
            if (File.Exists(path))// dosya var mı
            {
                FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                string okunanSifreli = sr.ReadLine();
                foreach (var item in okunanSifreli)
                {
                    okunanSifre += (Convert.ToChar(Convert.ToByte(item) - 8)).ToString();
                }
                okunanSifreli = sr.ReadLine();
                while (okunanSifreli != null)
                {
                    foreach (char item in okunanSifreli)// parçalara ayırarak işlem
                    {
                        if (item != '\n')
                        {
                            okunan += (Convert.ToChar(Convert.ToByte(item) - 8)).ToString();
                        }
                    }
                    okunan += "\n";
                    okunanSifreli = sr.ReadLine();
                }
                sr.Close();
                fs.Close();

            }
            else { System.Windows.Forms.MessageBox.Show("Dosya yok"); }

        }
       
/*tmm*/ public static void Write1(string path,string yazılacak,string sifre)
        {
            string yazılan=null;
            foreach (var item in sifre)
            {
                yazılan+=(Convert.ToChar(Convert.ToByte(item) + 8)).ToString();
            }
            yazılan += "\n";
            
            foreach (var item in yazılacak)//şifreleme
            {
                if (item!='\n')
                {
                    yazılan += (Convert.ToChar(Convert.ToByte(item)+8)).ToString();
                }
                else
                {
                    yazılan += "\n";
                }
            }
            yaz(path,yazılan); 
        }

        public static void Write2(string path, string yazılacak, string sifre) // bir sözlük yapıp bu sözlüğe her harfin karşılığı konacak
        {
           for (int i = 0; i < 556; i++)
            {
                var charReal = Convert.ToChar(i);
                var charFake = Convert.ToChar(556 - i);
                Dc.Add(charReal, charFake);
            }

            var sifreli = "";
            foreach (char c in sifre)
            {
                sifreli += Dc.FirstOrDefault(s => s.Key == c).Value;
            }
            sifreli += "\n";
            foreach (char c in yazılacak)
            {
                sifreli += Dc.FirstOrDefault(s => s.Key == c).Value;
            }
            yaz(path,sifre);

           


        }
        public static string Read2(string path)
        {
            string sifreli =oku(path);
            for (int i = 0; i < 556; i++)
            {
                var charReal = Convert.ToChar(i);
                var charFake = Convert.ToChar(556 - i);
                Dc.Add(charReal, charFake);
            }

            var cozulen = "";
            foreach (char c in sifreli)
            {
                if (c!='\n')
                {
                    cozulen += Dc.FirstOrDefault(s => s.Value == c).Key;

                }
                else
                {
                    cozulen += c;
                }
            }
            return cozulen;
        }
        public static void  Write3(string path, string yazılacak, string sifre)
        {
            string value = "abcçdefgğhıijklmnoöprsştuüvyzABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ1234567890+-*/:.;,_|?!é<>£'%&/()=£#$½{[]}";
            string key =   "+-*/:.;,_|?!é<>£'%&/()=£#$½{[]}EFGĞHIİJKLMNOÖPRSŞTUÜVYZ1234567890sştuüvyzABCÇDnoöprabcçdefgğhıijklm";
            int a = 0;
            char[] values=new char[value.Length];
            char[] keys= new char[key.Length];
            foreach (var item in value)
            {
                values[a] = item;a++;
            }a = 0;
            foreach (var itemKey in key  )
            {
                keys[a] = itemKey; a++;
            }
            a = 0;
            for (int i = 0; i <= values.Length ; i++)
            {
                Dc2.Add(keys[i],values[i]);
            }
            
            var sifreli = "";
            foreach (char c in sifre)
            {
                sifreli += Dc.FirstOrDefault(s => s.Key == c).Value;
            }
            sifreli += "\n";
            foreach (char c in yazılacak)
            {
                sifreli += Dc.FirstOrDefault(s => s.Key == c).Value;
            }
            yaz(path, sifre);


        }
        public static string Read3(string path)
        {
            string cozulecek = oku(path);
            var cozulen = "";

            #region   şifreleme islemi
            string value = "abcçdefgğhıijklmnoöprsştuüvyzABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ1234567890+-*/:.;,_|?!é<>£'%&/()=£#$½{[]}";
            string key = "+-*/:.;,_|?!é<>£'%&/()=£#$½{[]}EFGĞHIİJKLMNOÖPRSŞTUÜVYZ1234567890sştuüvyzABCÇDnoöprabcçdefgğhıijklm";
            int a = 0;
            char[] values = new char[value.Length];
            char[] keys = new char[key.Length];
            foreach (var item in value)
            {
                values[a] = item; a++;
            }
            a = 0;
            foreach (var itemKey in key)
            {
                keys[a] = itemKey; a++;
            }
            a = 0;
            for (int i = 0; i <= values.Length; i++)
            {
                Dc2.Add(keys[i], values[i]);
            }
            #endregion


            foreach (char c in cozulecek)
            {
                if (c != '\n')
                {
                    cozulen += Dc.FirstOrDefault(s => s.Value == c).Key;

                }
                else
                {
                    cozulen += c;
                }
            }
            return cozulen;






        }

    }
}
