using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace Zar_Atma_Oyunu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            if (Settings1.Default.Zar_sayisi)
            {

                zar_button.Location = new Point(328, 224);
                zar_button.Text = "Zar At";
            }
            else
            {

                zar_button.Location = new Point(328, 383);
                zar_button.Text = "Zar At";
            }

            if (Settings1.Default.Zar_sesi)
            {
                ses_button.Image = imagelist_sound.Images[1];
                //ses_button.Location = new Point(710, 0);
                ses_button.Size = new Size(89, 25);
                ses_button.Text = "Ses Açık";
            }
            else
            {
                ses_button.Image = imagelist_sound.Images[0];
                //ses_button.Location = new Point(704, 0);
                ses_button.Size = new Size(97, 25);
                ses_button.Text = "Ses Kapalı";
            }



            if (Settings1.Default.Zar_sayisi)        //  true = çift    false = tek
            {
                cift_checkbox.Checked = true;
                tek_checkbox.Checked = false;
            }
            else
            {
                tek_checkbox.Checked = true;
                cift_checkbox.Checked = false;
            }


            if (Settings1.Default.Tema == 0)            // standart = 0    mavi = 1    kırmızı = 2
            {
                standart_checkbox.Checked = true;
                mavi_checkbox.Checked = false;
                kırmızı_checkbox.Checked = false;
            }
            if (Settings1.Default.Tema == 1)
            {
                standart_checkbox.Checked = false;
                mavi_checkbox.Checked = true;
                kırmızı_checkbox.Checked = false;
            }
            if (Settings1.Default.Tema == 2)
            {
                standart_checkbox.Checked = false;
                mavi_checkbox.Checked = false;
                kırmızı_checkbox.Checked = true;
            }
        }

        string noktaekleme = "Zar atılıyor";
        string nokta = ".";
        string sonuc = "Zar atılıyor";

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (Settings1.Default.Zar_sayisi)
            {

                zar_button.Location = new Point(327, 224);
            }
            else
            {

                zar_button.Location = new Point(327, 383);
            }

            zar_button.Text = sonuc;
            sonuc = noktaekleme += nokta;
        }

        private void zar_button_Click(object sender, EventArgs e)
        {
            if (Settings1.Default.Zar_sesi)
            {
                SoundPlayer player = new SoundPlayer();
                player.SoundLocation = "zar_sound_effect_77db.wav";
                player.Play();
            }
            
            zar_button.Enabled = false;
            




            timer2.Start();
            timer1.Start();
            timer3.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer3.Stop();
            timer1.Stop();
            timer2.Stop();
            noktaekleme = "Zar atılıyor";
            sonuc = "Zar atılıyor";
            zar_button.Text = "Zar At";
            if (Settings1.Default.Zar_sayisi)
            {
                zar_button.Location = new Point(327, 224);
            }
            else
            {
                zar_button.Location = new Point(327, 383);
            }

            zar_button.Enabled = true;
            
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            Random rndm = new Random();
            int zar1 = rndm.Next(0, 6);
            int zar2 = rndm.Next(0, 6);

            if (standart_checkbox.Checked)
            {
                pictureBox1.Image = imagelist_standart.Images[zar1];
                pictureBox2.Image = imagelist_standart.Images[zar2];
            }
            if (mavi_checkbox.Checked)
            {
                pictureBox1.Image = imagelist_mavi.Images[zar1];
                pictureBox2.Image = imagelist_mavi.Images[zar2];
            }
            if (kırmızı_checkbox.Checked)
            {
                pictureBox1.Image = imagelist_kirmizi.Images[zar1];
                pictureBox2.Image = imagelist_kirmizi.Images[zar2];
            }
        }

        private void cift_checkbox_Click(object sender, EventArgs e)
        {
            if (cift_checkbox.Checked == false)
            {
                cift_checkbox.Checked = true;
            }
            else
            {
                cift_checkbox.Checked = true;
            }
        }

        private void tek_checkbox_Click(object sender, EventArgs e)
        {
            if (tek_checkbox.Checked == false)
            {
                tek_checkbox.Checked = true;
            }
            else
            {
                tek_checkbox.Checked = true;
            }
        }

        private void cift_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            if (tek_checkbox.Checked)
            {
                tek_checkbox.Checked = false;
            }

            pictureBox2.Visible = true;
            pictureBox1.Location = new Point(107, 149);
            zar_button.Location = new Point(327, 224);

            Settings1.Default.Zar_sayisi = true;
            Settings1.Default.Save();
        }

        private void tek_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            if (cift_checkbox.Checked)
            {
                cift_checkbox.Checked = false;
            }

            pictureBox2.Visible = false;
            pictureBox1.Location = new Point(304, 149);
            zar_button.Location = new Point(327, 383);

            Settings1.Default.Zar_sayisi = false;
            Settings1.Default.Save();
        }

        private void standart_checkbox_Click(object sender, EventArgs e)
        {
            if (standart_checkbox.Checked == false)
            {
                standart_checkbox.Checked = true;
            }
            else
            {
                standart_checkbox.Checked = true;
            }
        }

        private void mavi_checkbox_Click(object sender, EventArgs e)
        {
            if (mavi_checkbox.Checked == false)
            {
                mavi_checkbox.Checked = true;
            }
            else
            {
                mavi_checkbox.Checked = true;
            }
        }

        private void kırmızı_checkbox_Click(object sender, EventArgs e)
        {
            if (kırmızı_checkbox.Checked == false)
            {
                kırmızı_checkbox.Checked = true;
            }
            else
            {
                kırmızı_checkbox.Checked = true;
            }
        }

        private void standart_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            if (mavi_checkbox.Checked || kırmızı_checkbox.Checked)
            {
                mavi_checkbox.Checked = false;
                kırmızı_checkbox.Checked = false;

            }

            Settings1.Default.Tema = 0;
            Settings1.Default.Save();
        }

        private void mavi_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            if (standart_checkbox.Checked || kırmızı_checkbox.Checked)
            {
                standart_checkbox.Checked = false;
                kırmızı_checkbox.Checked = false;
            }

            Settings1.Default.Tema = 1;
            Settings1.Default.Save();
        }

        private void kırmızı_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            if (standart_checkbox.Checked || mavi_checkbox.Checked)
            {
                standart_checkbox.Checked = false;
                mavi_checkbox.Checked = false;
            }

            Settings1.Default.Tema = 2;
            Settings1.Default.Save();
        }

        private void ses_button_Click(object sender, EventArgs e)
        {
            if (ses_button.Text == "Ses Kapalı")
            {
                ses_button.Image = imagelist_sound.Images[1];
                //ses_button.Location = new Point(710, 0);
                ses_button.Size = new Size(89, 25);
                ses_button.Text = "Ses Açık";
                Settings1.Default.Zar_sesi = true;
            }
            else
            {
                ses_button.Image = imagelist_sound.Images[0];
                //ses_button.Location = new Point(704, 0);
                ses_button.Size = new Size (97, 25);
                ses_button.Text = "Ses Kapalı";
                Settings1.Default.Zar_sesi = false;
            }

            Settings1.Default.Save();
        }
























        /* 
        
        çift konumları 
        picturebox1 = 113; 87
        picturebox2 = 520; 87
        zar_button = 327, 224


        tek konumları
        picturebox1 = 315, 87
        picturebox2 = 520; 87
        zar_button = 327, 383

        */
    }
}
