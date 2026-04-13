using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Windows.Forms;

namespace _220601041_nesneodev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        private void Form1_Load(object sender, EventArgs e)
        {
           
            notifyIcon1.Icon = SystemIcons.Information;
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(3000, "Programa hoş geldiniz!", "Nesne Yönelimli Programlama Ödev 1\nTekCift", ToolTipIcon.Info);

           
            maskedTextBox1.Text = "1";
            maskedTextBox2.Text = "10000";

         
            ListViewSutunHazirla(listView1);
            ListViewSutunHazirla(listView2);
            ListViewSutunHazirla(listView3);
            ListViewSutunHazirla(listView4);

            // MessageBox.Show("Form Load çalıştı!"); bunu bildirim geliyor mu diye kontrol amaçlı ekledim, kaldırabilirsiniz.
        }

        
        private bool AsalSayiKontrol(int sayi)
        {
            if (sayi < 2) return false;
            for (int i = 2; i <= Math.Sqrt(sayi); i++)
            {
                if (sayi % i == 0) return false;
            }
            return true;
        }

        private bool MukemmelSayiKontrol(int sayi)
        {
            if (sayi < 1) return false;
            int toplam = 0;

            for (int i = 1; i < sayi; i++)
            {
                if (sayi % i == 0)
                {
                    toplam += i;
                }
            }
            return toplam == sayi;
        }

        
        private bool VerileriDogrula(out int baslangic, out int bitis)
        {
            baslangic = 0;
            bitis = 0;

            bool baslangicGecerli = int.TryParse(maskedTextBox1.Text.Trim(), out baslangic);

            bool bitisGecerli = int.TryParse(maskedTextBox2.Text.Trim(), out bitis);

            if (!baslangicGecerli || !bitisGecerli)
            {
                MessageBox.Show("Lütfen başlangıç ve bitiş alanlarına geçerli sayılar giriniz!", "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (baslangic > bitis)
            {
                MessageBox.Show("Başlangıç değeri, bitiş değerinden büyük olamaz!", "Mantık Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

      
        private void button1_Click(object sender, EventArgs e)
        {

            int baslangic, bitis;

            if (!VerileriDogrula(out baslangic, out bitis)) return;

         
            EkranlariTemizle();

            List<int> tekSayilar = new List<int>();

            List<int> ciftSayilar = new List<int>();

            List<int> asalSayilar = new List<int>();

            List<int> mukemmelSayilar = new List<int>();


            for (int i = baslangic; i <= bitis; i++)
            {
                if (i % 2 != 0) tekSayilar.Add(i);
                else ciftSayilar.Add(i);

                if (AsalSayiKontrol(i)) asalSayilar.Add(i);

                if (MukemmelSayiKontrol(i)) mukemmelSayilar.Add(i);
            }

          
            ListeleriEkranaYazdir(listView1, tekSayilar);

            ListeleriEkranaYazdir(listView2, ciftSayilar);

            ListeleriEkranaYazdir(listView3, asalSayilar);

            ListeleriEkranaYazdir(listView4, mukemmelSayilar);
        }

        
        private void ListViewSutunHazirla(ListView lv)
        {
            lv.View = View.Details;
            lv.GridLines = true;
            lv.FullRowSelect = true;
            lv.Columns.Clear();
            lv.Columns.Add("Sayılar", 150);
        }

        private void EkranlariTemizle()
        {

            listView1.Items.Clear();
            listView2.Items.Clear();
            listView3.Items.Clear();
            listView4.Items.Clear();
        }

        private void ListeleriEkranaYazdir(ListView lv, List<int> sayilar)
        {

            if (sayilar.Count == 0) return;

            BigInteger toplam = 0;
            BigInteger carpim = 1;

            lv.BeginUpdate();

            foreach (int sayi in sayilar)
            {

                lv.Items.Add(sayi.ToString());
                toplam += sayi;
                carpim *= sayi;
            }

            lv.Items.Add("------------------");

            ListViewItem itemToplam = new ListViewItem("TOPLAM: " + toplam.ToString());
            itemToplam.BackColor = Color.LightYellow;
            lv.Items.Add(itemToplam);

            ListViewItem itemCarpim = new ListViewItem("ÇARPIM: " + carpim.ToString());
            itemCarpim.BackColor = Color.LightCyan;
            lv.Items.Add(itemCarpim);

            lv.EndUpdate();
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
            {
                
                tabControl1.SelectedIndex++;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex > 0)
            {
               
                tabControl1.SelectedIndex--;
            }
        }
    }
}
//emre gündüz, 220601041