namespace HayvanSesSistemi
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
            label1 = new Label();
            cmbHayvanTuru = new ComboBox();
            label2 = new Label();
            txtHayvanAdi = new TextBox();
            btnEkle = new Button();
            label3 = new Label();
            lstSesKayitlari = new ListBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            lstHayvanlar = new ListBox();
            btnTumSesler = new Button();
            btnSesCikar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 40);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 0;
            label1.Text = "Hayvan Türü:";
            // 
            // cmbHayvanTuru
            // 
            cmbHayvanTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHayvanTuru.FormattingEnabled = true;
            cmbHayvanTuru.Location = new Point(98, 37);
            cmbHayvanTuru.Name = "cmbHayvanTuru";
            cmbHayvanTuru.Size = new Size(121, 23);
            cmbHayvanTuru.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 92);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 2;
            label2.Text = "Hayvan Adi:";
            // 
            // txtHayvanAdi
            // 
            txtHayvanAdi.Location = new Point(98, 89);
            txtHayvanAdi.Name = "txtHayvanAdi";
            txtHayvanAdi.Size = new Size(121, 23);
            txtHayvanAdi.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(63, 129);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(98, 23);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Sisteme Kaydet";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(342, 39);
            label3.Name = "label3";
            label3.Size = new Size(127, 15);
            label3.TabIndex = 5;
            label3.Text = "Ses Kayıtları ve Çıktılar:";
            // 
            // lstSesKayitlari
            // 
            lstSesKayitlari.FormattingEnabled = true;
            lstSesKayitlari.Location = new Point(359, 67);
            lstSesKayitlari.Name = "lstSesKayitlari";
            lstSesKayitlari.Size = new Size(231, 139);
            lstSesKayitlari.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEkle);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbHayvanTuru);
            groupBox1.Controls.Add(txtHayvanAdi);
            groupBox1.Location = new Point(41, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(234, 158);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 271);
            label4.Name = "label4";
            label4.Size = new Size(98, 15);
            label4.TabIndex = 8;
            label4.Text = "Kayıtlı Hayvanlar:";
            // 
            // lstHayvanlar
            // 
            lstHayvanlar.FormattingEnabled = true;
            lstHayvanlar.Location = new Point(44, 302);
            lstHayvanlar.Name = "lstHayvanlar";
            lstHayvanlar.Size = new Size(231, 94);
            lstHayvanlar.TabIndex = 9;
            // 
            // btnTumSesler
            // 
            btnTumSesler.Location = new Point(362, 271);
            btnTumSesler.Name = "btnTumSesler";
            btnTumSesler.Size = new Size(107, 50);
            btnTumSesler.TabIndex = 10;
            btnTumSesler.Text = "Tüm Hayvanların Sesini Çal";
            btnTumSesler.UseVisualStyleBackColor = true;
            btnTumSesler.Click += btnTumSesler_Click;
            // 
            // btnSesCikar
            // 
            btnSesCikar.Location = new Point(483, 271);
            btnSesCikar.Name = "btnSesCikar";
            btnSesCikar.Size = new Size(107, 50);
            btnSesCikar.TabIndex = 11;
            btnSesCikar.Text = "Seçili Hayvanın Sesini Çal";
            btnSesCikar.UseVisualStyleBackColor = true;
            btnSesCikar.Click += btnSesCikar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(615, 450);
            Controls.Add(btnSesCikar);
            Controls.Add(btnTumSesler);
            Controls.Add(lstHayvanlar);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(lstSesKayitlari);
            Controls.Add(label3);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbHayvanTuru;
        private Label label2;
        private TextBox txtHayvanAdi;
        private Button btnEkle;
        private Label label3;
        private ListBox lstSesKayitlari;
        private GroupBox groupBox1;
        private Label label4;
        private ListBox lstHayvanlar;
        private Button btnTumSesler;
        private Button btnSesCikar;
    }
}
