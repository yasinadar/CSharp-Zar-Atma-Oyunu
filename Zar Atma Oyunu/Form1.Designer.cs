
namespace Zar_Atma_Oyunu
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.imagelist_standart = new System.Windows.Forms.ImageList(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.standart_checkbox = new System.Windows.Forms.CheckBox();
            this.mavi_checkbox = new System.Windows.Forms.CheckBox();
            this.kırmızı_checkbox = new System.Windows.Forms.CheckBox();
            this.cift_checkbox = new System.Windows.Forms.CheckBox();
            this.tek_checkbox = new System.Windows.Forms.CheckBox();
            this.tema = new System.Windows.Forms.Label();
            this.zar_sayisi = new System.Windows.Forms.Label();
            this.imagelist_mavi = new System.Windows.Forms.ImageList(this.components);
            this.imagelist_kirmizi = new System.Windows.Forms.ImageList(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.ses_button = new System.Windows.Forms.Button();
            this.imagelist_sound = new System.Windows.Forms.ImageList(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.zar_button = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // imagelist_standart
            // 
            this.imagelist_standart.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imagelist_standart.ImageStream")));
            this.imagelist_standart.TransparentColor = System.Drawing.Color.Transparent;
            this.imagelist_standart.Images.SetKeyName(0, "s (1).png");
            this.imagelist_standart.Images.SetKeyName(1, "s (2).png");
            this.imagelist_standart.Images.SetKeyName(2, "s (3).png");
            this.imagelist_standart.Images.SetKeyName(3, "s (4).png");
            this.imagelist_standart.Images.SetKeyName(4, "s (5).png");
            this.imagelist_standart.Images.SetKeyName(5, "s (6).png");
            // 
            // timer1
            // 
            this.timer1.Interval = 1250;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 250;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // standart_checkbox
            // 
            this.standart_checkbox.AutoSize = true;
            this.standart_checkbox.BackColor = System.Drawing.Color.Transparent;
            this.standart_checkbox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.standart_checkbox.Location = new System.Drawing.Point(58, 4);
            this.standart_checkbox.Name = "standart_checkbox";
            this.standart_checkbox.Size = new System.Drawing.Size(72, 18);
            this.standart_checkbox.TabIndex = 4;
            this.standart_checkbox.Text = "Standart";
            this.standart_checkbox.UseVisualStyleBackColor = false;
            this.standart_checkbox.CheckedChanged += new System.EventHandler(this.standart_checkbox_CheckedChanged);
            this.standart_checkbox.Click += new System.EventHandler(this.standart_checkbox_Click);
            // 
            // mavi_checkbox
            // 
            this.mavi_checkbox.AutoSize = true;
            this.mavi_checkbox.BackColor = System.Drawing.Color.Transparent;
            this.mavi_checkbox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mavi_checkbox.Location = new System.Drawing.Point(130, 4);
            this.mavi_checkbox.Name = "mavi_checkbox";
            this.mavi_checkbox.Size = new System.Drawing.Size(51, 18);
            this.mavi_checkbox.TabIndex = 5;
            this.mavi_checkbox.Text = "Mavi";
            this.mavi_checkbox.UseVisualStyleBackColor = false;
            this.mavi_checkbox.CheckedChanged += new System.EventHandler(this.mavi_checkbox_CheckedChanged);
            this.mavi_checkbox.Click += new System.EventHandler(this.mavi_checkbox_Click);
            // 
            // kırmızı_checkbox
            // 
            this.kırmızı_checkbox.AutoSize = true;
            this.kırmızı_checkbox.BackColor = System.Drawing.Color.Transparent;
            this.kırmızı_checkbox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kırmızı_checkbox.Location = new System.Drawing.Point(181, 4);
            this.kırmızı_checkbox.Name = "kırmızı_checkbox";
            this.kırmızı_checkbox.Size = new System.Drawing.Size(64, 18);
            this.kırmızı_checkbox.TabIndex = 6;
            this.kırmızı_checkbox.Text = "Kırmızı";
            this.kırmızı_checkbox.UseVisualStyleBackColor = false;
            this.kırmızı_checkbox.CheckedChanged += new System.EventHandler(this.kırmızı_checkbox_CheckedChanged);
            this.kırmızı_checkbox.Click += new System.EventHandler(this.kırmızı_checkbox_Click);
            // 
            // cift_checkbox
            // 
            this.cift_checkbox.AutoSize = true;
            this.cift_checkbox.BackColor = System.Drawing.Color.Transparent;
            this.cift_checkbox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cift_checkbox.Location = new System.Drawing.Point(362, 4);
            this.cift_checkbox.Name = "cift_checkbox";
            this.cift_checkbox.Size = new System.Drawing.Size(45, 18);
            this.cift_checkbox.TabIndex = 7;
            this.cift_checkbox.Text = "Çift";
            this.cift_checkbox.UseVisualStyleBackColor = false;
            this.cift_checkbox.CheckedChanged += new System.EventHandler(this.cift_checkbox_CheckedChanged);
            this.cift_checkbox.Click += new System.EventHandler(this.cift_checkbox_Click);
            // 
            // tek_checkbox
            // 
            this.tek_checkbox.AutoSize = true;
            this.tek_checkbox.BackColor = System.Drawing.Color.Transparent;
            this.tek_checkbox.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tek_checkbox.Location = new System.Drawing.Point(409, 4);
            this.tek_checkbox.Name = "tek_checkbox";
            this.tek_checkbox.Size = new System.Drawing.Size(46, 18);
            this.tek_checkbox.TabIndex = 8;
            this.tek_checkbox.Text = "Tek";
            this.tek_checkbox.UseVisualStyleBackColor = false;
            this.tek_checkbox.CheckedChanged += new System.EventHandler(this.tek_checkbox_CheckedChanged);
            this.tek_checkbox.Click += new System.EventHandler(this.tek_checkbox_Click);
            // 
            // tema
            // 
            this.tema.AutoSize = true;
            this.tema.BackColor = System.Drawing.Color.Transparent;
            this.tema.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tema.Location = new System.Drawing.Point(4, 3);
            this.tema.Name = "tema";
            this.tema.Size = new System.Drawing.Size(50, 19);
            this.tema.TabIndex = 10;
            this.tema.Text = "Tema";
            // 
            // zar_sayisi
            // 
            this.zar_sayisi.AutoSize = true;
            this.zar_sayisi.BackColor = System.Drawing.Color.Transparent;
            this.zar_sayisi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.zar_sayisi.Location = new System.Drawing.Point(274, 3);
            this.zar_sayisi.Name = "zar_sayisi";
            this.zar_sayisi.Size = new System.Drawing.Size(83, 19);
            this.zar_sayisi.TabIndex = 11;
            this.zar_sayisi.Text = "Zar Sayısı";
            // 
            // imagelist_mavi
            // 
            this.imagelist_mavi.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imagelist_mavi.ImageStream")));
            this.imagelist_mavi.TransparentColor = System.Drawing.Color.Transparent;
            this.imagelist_mavi.Images.SetKeyName(0, "m (1).png");
            this.imagelist_mavi.Images.SetKeyName(1, "m (2).png");
            this.imagelist_mavi.Images.SetKeyName(2, "m (3).png");
            this.imagelist_mavi.Images.SetKeyName(3, "m (4).png");
            this.imagelist_mavi.Images.SetKeyName(4, "m (5).png");
            this.imagelist_mavi.Images.SetKeyName(5, "m (6).png");
            // 
            // imagelist_kirmizi
            // 
            this.imagelist_kirmizi.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imagelist_kirmizi.ImageStream")));
            this.imagelist_kirmizi.TransparentColor = System.Drawing.Color.Transparent;
            this.imagelist_kirmizi.Images.SetKeyName(0, "k (1).png");
            this.imagelist_kirmizi.Images.SetKeyName(1, "k (2).png");
            this.imagelist_kirmizi.Images.SetKeyName(2, "k (3).png");
            this.imagelist_kirmizi.Images.SetKeyName(3, "k (4).png");
            this.imagelist_kirmizi.Images.SetKeyName(4, "k (5).png");
            this.imagelist_kirmizi.Images.SetKeyName(5, "k (6).png");
            // 
            // timer3
            // 
            this.timer3.Interval = 50;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.ses_button);
            this.panel2.Controls.Add(this.standart_checkbox);
            this.panel2.Controls.Add(this.mavi_checkbox);
            this.panel2.Controls.Add(this.zar_sayisi);
            this.panel2.Controls.Add(this.tek_checkbox);
            this.panel2.Controls.Add(this.kırmızı_checkbox);
            this.panel2.Controls.Add(this.cift_checkbox);
            this.panel2.Controls.Add(this.tema);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 480);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 25);
            this.panel2.TabIndex = 13;
            // 
            // ses_button
            // 
            this.ses_button.BackColor = System.Drawing.Color.Transparent;
            this.ses_button.FlatAppearance.BorderSize = 0;
            this.ses_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ses_button.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ses_button.Image = global::Zar_Atma_Oyunu.Properties.Resources.sound_icon_on;
            this.ses_button.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ses_button.Location = new System.Drawing.Point(711, 0);
            this.ses_button.Name = "ses_button";
            this.ses_button.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ses_button.Size = new System.Drawing.Size(88, 25);
            this.ses_button.TabIndex = 14;
            this.ses_button.Text = "Ses Açık";
            this.ses_button.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ses_button.UseVisualStyleBackColor = false;
            this.ses_button.Click += new System.EventHandler(this.ses_button_Click);
            // 
            // imagelist_sound
            // 
            this.imagelist_sound.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imagelist_sound.ImageStream")));
            this.imagelist_sound.TransparentColor = System.Drawing.Color.Transparent;
            this.imagelist_sound.Images.SetKeyName(0, "sound_icon_off.png");
            this.imagelist_sound.Images.SetKeyName(1, "sound_icon_on.png");
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.zar_button);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 480);
            this.panel1.TabIndex = 12;
            // 
            // zar_button
            // 
            this.zar_button.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("zar_button.BackgroundImage")));
            this.zar_button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.zar_button.FlatAppearance.BorderSize = 0;
            this.zar_button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.zar_button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.zar_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.zar_button.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.zar_button.ForeColor = System.Drawing.Color.White;
            this.zar_button.Location = new System.Drawing.Point(328, 224);
            this.zar_button.Name = "zar_button";
            this.zar_button.Size = new System.Drawing.Size(143, 42);
            this.zar_button.TabIndex = 6;
            this.zar_button.Text = "Zar At";
            this.zar_button.UseVisualStyleBackColor = true;
            this.zar_button.Click += new System.EventHandler(this.zar_button_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.Location = new System.Drawing.Point(107, 149);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(190, 190);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.Location = new System.Drawing.Point(500, 149);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(190, 190);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 505);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button zar_button;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ImageList imagelist_standart;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.CheckBox standart_checkbox;
        private System.Windows.Forms.CheckBox mavi_checkbox;
        private System.Windows.Forms.CheckBox kırmızı_checkbox;
        private System.Windows.Forms.CheckBox cift_checkbox;
        private System.Windows.Forms.CheckBox tek_checkbox;
        private System.Windows.Forms.Label tema;
        private System.Windows.Forms.Label zar_sayisi;
        private System.Windows.Forms.ImageList imagelist_mavi;
        private System.Windows.Forms.ImageList imagelist_kirmizi;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ImageList imagelist_sound;
        private System.Windows.Forms.Button ses_button;
    }
}

