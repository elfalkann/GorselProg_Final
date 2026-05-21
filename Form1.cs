using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using Microsoft.VisualBasic;

namespace GorselProg_Final
{
    public partial class Form1 : Form
    {
        List<Kisi> kisiler = new List<Kisi>();
        private string secilenFoto = "";

        public Form1()
        {
            InitializeComponent();
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            DaireYap(PictureBox1);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "")
            {
                MessageBox.Show("Ad boş olamaz!");
                return;
            }

            Kisi yeni = new Kisi();
            yeni.Ad = txtAd.Text;
            yeni.Adres = txtAdres.Text;
            yeni.Telefon = txtTel.Text;
            yeni.Email = txtMail.Text;
            yeni.Foto = secilenFoto;

            kisiler.Add(yeni);

            ListeyiGuncelle();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                kisiler.RemoveAt(listBox1.SelectedIndex);
                ListeyiGuncelle();
            }
        }

        void ListeyiGuncelle()
        {
            listBox1.Items.Clear();


            kisiler = kisiler.OrderBy(x => x.Ad).ToList();

            foreach (Kisi k in kisiler)
            {
                listBox1.Items.Add(k.Ad + " - " + k.Telefon);
            }
        }

        void Temizle()
        {
            txtAd.Clear();
            txtAdres.Clear();
            txtTel.Clear();
            txtMail.Clear();
            PictureBox1.Image = null;
            secilenFoto = "";
        }


        private void btnFotoEkle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Fotoğraf Seç";
            ofd.Filter = "Resim Dosyaları (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                secilenFoto = ofd.FileName;
                PictureBox1.Image = Image.FromFile(secilenFoto);
            }
        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = listBox1.SelectedIndex;

            if (listBox1.SelectedItem is Kisi seciliKisi)
            {
                txtAd.Text = seciliKisi.Ad;
                txtTel.Text = seciliKisi.Telefon;
                txtAdres.Text = seciliKisi.Adres;
                txtMail.Text = seciliKisi.Email;
            }
        }


        void DaireYap(PictureBox pb)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(gp);
        }


        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Pen pen = new Pen(Color.DeepSkyBlue, 3);
            e.Graphics.DrawEllipse(pen, 1, 1, PictureBox1.Width - 3, PictureBox1.Height - 3);
        }



        class Kisi
        {
            public string Ad { get; set; }
            public string Adres { get; set; }
            public string Telefon { get; set; }
            public string Email { get; set; }
            public string Foto { get; set; }

            public override string ToString()
            {
                return Ad + " - " + Telefon;
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedItem is Kisi seciliKisi)
            {
                seciliKisi.Ad = txtAd.Text;
                seciliKisi.Telefon = txtTel.Text;
                seciliKisi.Adres = txtAdres.Text;
                seciliKisi.Email = txtMail.Text;

                listBox1.Items[listBox1.SelectedIndex] = seciliKisi;
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = Microsoft.VisualBasic.Interaction.InputBox(
            "Aranacak kişiyi gir:",
            "Kişi Ara",
            "");

            listBox1.Items.Clear();

            var sonuc = kisiler
                .Where(x => x.Ad.ToLower().Contains(aranan.ToLower()));

            foreach (var k in sonuc)
            {
                listBox1.Items.Add(k);
            }
        }
    }
}
