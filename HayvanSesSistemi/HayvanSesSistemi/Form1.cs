using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HayvanSesSistemiSinif;

namespace HayvanSesSistemi
{
    public partial class Form1 : Form
    {
        private List<Hayvan> hayvanListesi = new List<Hayvan>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbHayvanTuru.Items.Add("Köpek");
            cmbHayvanTuru.Items.Add("Ördek");
            cmbHayvanTuru.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtHayvanAdi.Text.Trim();
                string secilenTur = cmbHayvanTuru.SelectedItem.ToString();

                Hayvan yeniHayvan = null;

                if (secilenTur == "Köpek")
                {
                    yeniHayvan = new Kopek(ad);
                }
                else if (secilenTur == "Ördek")
                {
                    yeniHayvan = new Ordek(ad);
                }

                if (yeniHayvan != null)
                {
                    hayvanListesi.Add(yeniHayvan);
                    ListeyiGuncelle();
                    lstSesKayitlari.Items.Add($"[KAYIT] {yeniHayvan} sisteme eklendi.");
                    txtHayvanAdi.Clear();
                    txtHayvanAdi.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSesCikar_Click(object sender, EventArgs e)
        {
            if (lstHayvanlar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen listeden bir hayvan seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Hayvan seciliHayvan = hayvanListesi[lstHayvanlar.SelectedIndex];
            string sesCiktisi = seciliHayvan.SesCikar();

            lstSesKayitlari.Items.Add($"[ÇALINIYOR] {sesCiktisi}");
        }

        private void btnTumSesler_Click(object sender, EventArgs e)
        {
            if (hayvanListesi.Count == 0)
            {
                MessageBox.Show("Sistemde kayıtlı hayvan bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lstSesKayitlari.Items.Add("--- Tüm Sesler Çalınıyor ---");
            foreach (Hayvan hayvan in hayvanListesi)
            {
                lstSesKayitlari.Items.Add(hayvan.SesCikar());
            }
        }

        private void ListeyiGuncelle()
        {
            lstHayvanlar.Items.Clear();
            foreach (Hayvan hayvan in hayvanListesi)
            {
                lstHayvanlar.Items.Add(hayvan);
            }
        }
    }
}