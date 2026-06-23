namespace HayvanSahiplendirme
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            Kullanıcılar = new DataGridView();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtHayvanIsim = new TextBox();
            txtTur = new TextBox();
            txtCins = new TextBox();
            txtYas = new TextBox();
            txtCinsiyet = new TextBox();
            txtSaglik = new TextBox();
            btnHayvanEkle = new Button();
            btnHayvanListele = new Button();
            dgvHayvanlar = new DataGridView();
            labelKullaniciID = new Label();
            labelHayvanID = new Label();
            labelTarih = new Label();
            txtKullaniciID = new TextBox();
            txtHayvanID = new TextBox();
            txtTarih = new TextBox();
            btnSahiplendir = new Button();
            label12 = new Label();
            pictureBox1 = new PictureBox();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            ((System.ComponentModel.ISupportInitialize)Kullanıcılar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHayvanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 54);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 0;
            label1.Text = "Ad";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 87);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 1;
            label2.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 120);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 2;
            label3.Text = "Telefon";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 157);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(60, 190);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 4;
            label5.Text = "Adres";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(113, 54);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(113, 84);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(113, 117);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 7;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(113, 150);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 8;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(113, 183);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.LightGreen;
            button1.Location = new Point(302, 65);
            button1.Name = "button1";
            button1.Size = new Size(94, 76);
            button1.TabIndex = 10;
            button1.Text = "👤 Kullanıcı Ekle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSkyBlue;
            button2.Location = new Point(302, 147);
            button2.Name = "button2";
            button2.Size = new Size(94, 71);
            button2.TabIndex = 11;
            button2.Text = "📋 Kullanıcı Listele";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Kullanıcılar
            // 
            Kullanıcılar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Kullanıcılar.BackgroundColor = Color.White;
            Kullanıcılar.BorderStyle = BorderStyle.Fixed3D;
            Kullanıcılar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Kullanıcılar.GridColor = Color.LightGray;
            Kullanıcılar.Location = new Point(50, 251);
            Kullanıcılar.Name = "Kullanıcılar";
            Kullanıcılar.ReadOnly = true;
            Kullanıcılar.RowHeadersVisible = false;
            Kullanıcılar.RowHeadersWidth = 51;
            Kullanıcılar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Kullanıcılar.Size = new Size(462, 279);
            Kullanıcılar.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(542, 45);
            label6.Name = "label6";
            label6.Size = new Size(36, 20);
            label6.TabIndex = 13;
            label6.Text = "İsim";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(548, 72);
            label7.Name = "label7";
            label7.Size = new Size(30, 20);
            label7.TabIndex = 14;
            label7.Text = "Tür";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(542, 103);
            label8.Name = "label8";
            label8.Size = new Size(36, 20);
            label8.TabIndex = 15;
            label8.Text = "Cins";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(548, 141);
            label9.Name = "label9";
            label9.Size = new Size(30, 20);
            label9.TabIndex = 16;
            label9.Text = "Yaş";
            label9.Click += label9_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(518, 175);
            label10.Name = "label10";
            label10.Size = new Size(60, 20);
            label10.TabIndex = 17;
            label10.Text = "Cinsiyet";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(472, 206);
            label11.Name = "label11";
            label11.Size = new Size(106, 20);
            label11.TabIndex = 18;
            label11.Text = "Sağlık Durumu";
            label11.Click += label11_Click;
            // 
            // txtHayvanIsim
            // 
            txtHayvanIsim.Location = new Point(584, 42);
            txtHayvanIsim.Name = "txtHayvanIsim";
            txtHayvanIsim.Size = new Size(125, 27);
            txtHayvanIsim.TabIndex = 19;
            // 
            // txtTur
            // 
            txtTur.Location = new Point(584, 72);
            txtTur.Name = "txtTur";
            txtTur.Size = new Size(125, 27);
            txtTur.TabIndex = 20;
            // 
            // txtCins
            // 
            txtCins.Location = new Point(584, 105);
            txtCins.Name = "txtCins";
            txtCins.Size = new Size(125, 27);
            txtCins.TabIndex = 21;
            // 
            // txtYas
            // 
            txtYas.Location = new Point(584, 138);
            txtYas.Name = "txtYas";
            txtYas.Size = new Size(125, 27);
            txtYas.TabIndex = 22;
            // 
            // txtCinsiyet
            // 
            txtCinsiyet.Location = new Point(584, 173);
            txtCinsiyet.Name = "txtCinsiyet";
            txtCinsiyet.Size = new Size(125, 27);
            txtCinsiyet.TabIndex = 23;
            // 
            // txtSaglik
            // 
            txtSaglik.Location = new Point(584, 206);
            txtSaglik.Name = "txtSaglik";
            txtSaglik.Size = new Size(125, 27);
            txtSaglik.TabIndex = 24;
            // 
            // btnHayvanEkle
            // 
            btnHayvanEkle.BackColor = Color.LightGreen;
            btnHayvanEkle.Location = new Point(783, 54);
            btnHayvanEkle.Name = "btnHayvanEkle";
            btnHayvanEkle.Size = new Size(94, 76);
            btnHayvanEkle.TabIndex = 25;
            btnHayvanEkle.Text = "🐾   Hayvan Ekle";
            btnHayvanEkle.UseVisualStyleBackColor = false;
            btnHayvanEkle.Click += btnHayvanEkle_Click;
            // 
            // btnHayvanListele
            // 
            btnHayvanListele.BackColor = Color.LightSkyBlue;
            btnHayvanListele.Location = new Point(783, 141);
            btnHayvanListele.Name = "btnHayvanListele";
            btnHayvanListele.Size = new Size(94, 69);
            btnHayvanListele.TabIndex = 26;
            btnHayvanListele.Text = "🐶   Hayvan Listele";
            btnHayvanListele.UseVisualStyleBackColor = false;
            btnHayvanListele.Click += btnHayvanListele_Click;
            // 
            // dgvHayvanlar
            // 
            dgvHayvanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHayvanlar.BackgroundColor = Color.White;
            dgvHayvanlar.BorderStyle = BorderStyle.Fixed3D;
            dgvHayvanlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHayvanlar.GridColor = Color.LightGray;
            dgvHayvanlar.Location = new Point(518, 251);
            dgvHayvanlar.Name = "dgvHayvanlar";
            dgvHayvanlar.ReadOnly = true;
            dgvHayvanlar.RowHeadersVisible = false;
            dgvHayvanlar.RowHeadersWidth = 51;
            dgvHayvanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHayvanlar.Size = new Size(504, 279);
            dgvHayvanlar.TabIndex = 27;
            // 
            // labelKullaniciID
            // 
            labelKullaniciID.AutoSize = true;
            labelKullaniciID.Location = new Point(1046, 238);
            labelKullaniciID.Name = "labelKullaniciID";
            labelKullaniciID.Size = new Size(84, 20);
            labelKullaniciID.TabIndex = 28;
            labelKullaniciID.Text = "Kullanıcı ID";
            // 
            // labelHayvanID
            // 
            labelHayvanID.AutoSize = true;
            labelHayvanID.Location = new Point(1046, 307);
            labelHayvanID.Name = "labelHayvanID";
            labelHayvanID.Size = new Size(77, 20);
            labelHayvanID.TabIndex = 29;
            labelHayvanID.Text = "Hayvan ID";
            // 
            // labelTarih
            // 
            labelTarih.AutoSize = true;
            labelTarih.Location = new Point(1064, 371);
            labelTarih.Name = "labelTarih";
            labelTarih.Size = new Size(40, 20);
            labelTarih.TabIndex = 30;
            labelTarih.Text = "Tarih";
            // 
            // txtKullaniciID
            // 
            txtKullaniciID.Location = new Point(1028, 261);
            txtKullaniciID.Name = "txtKullaniciID";
            txtKullaniciID.Size = new Size(125, 27);
            txtKullaniciID.TabIndex = 31;
            // 
            // txtHayvanID
            // 
            txtHayvanID.Location = new Point(1028, 330);
            txtHayvanID.Name = "txtHayvanID";
            txtHayvanID.Size = new Size(125, 27);
            txtHayvanID.TabIndex = 32;
            // 
            // txtTarih
            // 
            txtTarih.Location = new Point(1028, 394);
            txtTarih.Name = "txtTarih";
            txtTarih.Size = new Size(125, 27);
            txtTarih.TabIndex = 33;
            // 
            // btnSahiplendir
            // 
            btnSahiplendir.BackColor = Color.LightSalmon;
            btnSahiplendir.Location = new Point(1028, 454);
            btnSahiplendir.Name = "btnSahiplendir";
            btnSahiplendir.Size = new Size(125, 32);
            btnSahiplendir.TabIndex = 34;
            btnSahiplendir.Text = "🏠 Sahiplendir";
            btnSahiplendir.UseVisualStyleBackColor = false;
            btnSahiplendir.Click += btnSahiplendir_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label12.Location = new Point(302, 1);
            label12.Name = "label12";
            label12.Size = new Size(575, 38);
            label12.TabIndex = 35;
            label12.Text = "🐾 HAYVAN SAHİPLENDİRME SİSTEMİ 🐾";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(938, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(215, 139);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 36;
            pictureBox1.TabStop = false;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label13.Location = new Point(149, 215);
            label13.Name = "label13";
            label13.Size = new Size(177, 31);
            label13.TabIndex = 37;
            label13.Text = "KULLANICILAR";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label14.Location = new Point(715, 215);
            label14.Name = "label14";
            label14.Size = new Size(152, 31);
            label14.TabIndex = 38;
            label14.Text = "HAYVANLAR";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 162);
            label15.Location = new Point(938, 121);
            label15.Name = "label15";
            label15.Size = new Size(215, 23);
            label15.TabIndex = 39;
            label15.Text = "Bir yuva, bir hayat değiştirir.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1405, 725);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(pictureBox1);
            Controls.Add(label12);
            Controls.Add(btnSahiplendir);
            Controls.Add(txtTarih);
            Controls.Add(txtHayvanID);
            Controls.Add(txtKullaniciID);
            Controls.Add(labelTarih);
            Controls.Add(labelHayvanID);
            Controls.Add(labelKullaniciID);
            Controls.Add(dgvHayvanlar);
            Controls.Add(btnHayvanListele);
            Controls.Add(btnHayvanEkle);
            Controls.Add(txtSaglik);
            Controls.Add(txtCinsiyet);
            Controls.Add(txtYas);
            Controls.Add(txtCins);
            Controls.Add(txtTur);
            Controls.Add(txtHayvanIsim);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(Kullanıcılar);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Hayvan Sahiplendirme Sistemi";
            ((System.ComponentModel.ISupportInitialize)Kullanıcılar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHayvanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Button button1;
        private Button button2;
        private DataGridView Kullanıcılar;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtHayvanIsim;
        private TextBox txtTur;
        private TextBox txtCins;
        private TextBox txtYas;
        private TextBox txtCinsiyet;
        private TextBox txtSaglik;
        private Button btnHayvanEkle;
        private Button btnHayvanListele;
        private DataGridView dgvHayvanlar;
        private Label labelKullaniciID;
        private Label labelHayvanID;
        private Label labelTarih;
        private TextBox txtKullaniciID;
        private TextBox txtHayvanID;
        private TextBox txtTarih;
        private Button btnSahiplendir;
        private Label label12;
        private PictureBox pictureBox1;
        private Label label13;
        private Label label14;
        private Label label15;
    }
}
