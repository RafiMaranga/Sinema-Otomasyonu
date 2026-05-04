using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SinemaOtomasyonu
{
    public partial class Form1 : Form
    {
        // 1. SQL Server adresi
        string baglantiAdresi = "Server=RAFIMARANGA;Database=SinemaOtomasyonDB;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT FilmID, FilmAdi FROM Filmler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbFilmler.DataSource = dt;
                cmbFilmler.DisplayMember = "FilmAdi";
                cmbFilmler.ValueMember = "FilmID";
            }

            pnlKoltuklar.Width = 320;
            pnlKoltuklar.Height = 260;

            btnBiletSat.FlatStyle = FlatStyle.Flat;
            btnBiletSat.FlatAppearance.BorderSize = 0;
            btnBiletSat.BackColor = Color.DodgerBlue;
            btnBiletSat.ForeColor = Color.White;
            btnBiletSat.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnBiletSat.Cursor = Cursors.Hand;
            btnBiletSat.Width = 120;
            btnBiletSat.Height = 40;

            cmbFilmler.Font = new Font("Segoe UI", 11);
            cmbFilmler.FlatStyle = FlatStyle.Flat;
            cmbFilmler.BackColor = Color.WhiteSmoke;

            cmbSeanslar.Font = new Font("Segoe UI", 11);
            cmbSeanslar.FlatStyle = FlatStyle.Flat;
            cmbSeanslar.BackColor = Color.WhiteSmoke;

            // SEANS DEĞİŞTİĞİNDE TETİKLENECEK OLAYI MANUEL BAĞLIYORUZ (Hatasız çalışması için)
            cmbSeanslar.SelectedIndexChanged += CmbSeanslar_SelectedIndexChanged;

            txtAd.Font = new Font("Segoe UI", 11);
            txtAd.BorderStyle = BorderStyle.FixedSingle;
            txtAd.BackColor = Color.WhiteSmoke;

            txtSoyad.Font = new Font("Segoe UI", 11);
            txtSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtSoyad.BackColor = Color.WhiteSmoke;

            KoltuklariOlustur();

            // YENİ EKLENDİ: Form açılır açılmaz geçmiş satışları tabloya doldur
            SatilanBiletleriListele();
        }

        private void cmbFilmler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilmler.SelectedValue != null && cmbFilmler.SelectedValue is int)
            {
                int secilenFilmID = (int)cmbFilmler.SelectedValue;

                using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
                {
                    string sorgu = @"SELECT Sea.SeansID, 
                                            Sal.SalonAdi + ' - ' + CONVERT(varchar, Sea.SeansSaati, 108) AS SeansBilgisi 
                                     FROM Seanslar Sea
                                     INNER JOIN Salonlar Sal ON Sea.SalonID = Sal.SalonID
                                     WHERE Sea.FilmID = @FilmID";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@FilmID", secilenFilmID);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSeanslar.DataSource = dt;
                    cmbSeanslar.DisplayMember = "SeansBilgisi";
                    cmbSeanslar.ValueMember = "SeansID";
                }

                // Film değişince seans da değişeceği için koltukları kontrol et
                DoluKoltuklariBoya();
            }
        }

        // Seans menüsünden farklı bir saat seçildiğinde çalışacak
        private void CmbSeanslar_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoluKoltuklariBoya();
        }

        private void btnBiletSat_Click(object sender, EventArgs e)
        {
            if (cmbSeanslar.SelectedValue == null || string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen müşteri bilgilerini doldurun ve bir seans seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenSeansID = (int)cmbSeanslar.SelectedValue;
            string musteriAd = txtAd.Text;
            string musteriSoyad = txtSoyad.Text;

            // E-posta çakışmasını engellemek için benzersiz yapıyoruz
            string benzersizEk = DateTime.Now.Ticks.ToString().Substring(10);
            string otomatikEmail = musteriAd + benzersizEk + "@test.com";

            string rastgeleKoltuk = lblSecilenKoltuk.Text;

            if (rastgeleKoltuk == "Seçilmeyen Koltuk" || string.IsNullOrWhiteSpace(rastgeleKoltuk))
            {
                MessageBox.Show("Lütfen ekrandan yeşil renkli boş bir koltuk seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                baglanti.Open();

                string musteriSorgu = @"INSERT INTO Musteriler (Ad, Soyad, Email) 
                                        VALUES (@Ad, @Soyad, @Email);
                                        SELECT SCOPE_IDENTITY();";

                SqlCommand cmdMusteri = new SqlCommand(musteriSorgu, baglanti);
                cmdMusteri.Parameters.AddWithValue("@Ad", musteriAd);
                cmdMusteri.Parameters.AddWithValue("@Soyad", musteriSoyad);
                cmdMusteri.Parameters.AddWithValue("@Email", otomatikEmail);

                int yeniMusteriID = Convert.ToInt32(cmdMusteri.ExecuteScalar());

                string biletSorgu = @"INSERT INTO Biletler (SeansID, MusteriID, KoltukNo) 
                                      VALUES (@SeansID, @MusteriID, @Koltuk)";

                SqlCommand cmdBilet = new SqlCommand(biletSorgu, baglanti);
                cmdBilet.Parameters.AddWithValue("@SeansID", secilenSeansID);
                cmdBilet.Parameters.AddWithValue("@MusteriID", yeniMusteriID);
                cmdBilet.Parameters.AddWithValue("@Koltuk", rastgeleKoltuk);

                cmdBilet.ExecuteNonQuery();

                MessageBox.Show("Bilet başarıyla satıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtAd.Clear();
                txtSoyad.Clear();
                lblSecilenKoltuk.Text = "Seçilmeyen Koltuk";

                // BİLET SATILDIKTAN SONRA KOLTUKLARI ANINDA GÜNCELLE VE KIRMIZIYA BOYA!
                DoluKoltuklariBoya();

                // YENİ EKLENDİ: Bilet satıldıktan sonra tabloyu anında güncelle!
                SatilanBiletleriListele();
            }
        }

        private void KoltuklariOlustur()
        {
            pnlKoltuklar.Controls.Clear();
            char[] satirlar = { 'A', 'B', 'C', 'D' };

            for (int i = 0; i < satirlar.Length; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Button btnKoltuk = new Button();
                    btnKoltuk.Text = satirlar[i] + j.ToString();
                    btnKoltuk.Width = 50;
                    btnKoltuk.Height = 50;
                    btnKoltuk.Margin = new Padding(5);

                    btnKoltuk.FlatStyle = FlatStyle.Flat;
                    btnKoltuk.FlatAppearance.BorderSize = 0;
                    btnKoltuk.BackColor = Color.MediumSeaGreen;
                    btnKoltuk.ForeColor = Color.White;
                    btnKoltuk.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btnKoltuk.Cursor = Cursors.Hand;

                    btnKoltuk.Click += Koltuk_Click;
                    pnlKoltuklar.Controls.Add(btnKoltuk);
                }
            }
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button tiklananKoltuk = (Button)sender;

            // Önce sadece "Yeşil" olan (boş) koltukları tekrar yeşile boya (Kırmızıları elleme!)
            foreach (Control ctrl in pnlKoltuklar.Controls)
            {
                if (ctrl is Button && ctrl.BackColor != Color.Crimson)
                {
                    ctrl.BackColor = Color.MediumSeaGreen;
                }
            }

            tiklananKoltuk.BackColor = Color.DarkOrange;
            lblSecilenKoltuk.Text = tiklananKoltuk.Text;
        }

        //SQL'DEN DOLU KOLTUKLARI OKU VE EKRANDA KIRMIZIYA BOYA
        private void DoluKoltuklariBoya()
        {
            // 1. Önce tüm koltukları varsayılan hale (Yeşil ve Tıklanabilir) getir
            foreach (Control ctrl in pnlKoltuklar.Controls)
            {
                if (ctrl is Button)
                {
                    ctrl.BackColor = Color.MediumSeaGreen;
                    ctrl.Enabled = true; // Kilidi aç
                }
            }

            // Eğer geçerli bir seans seçilmediyse işlemi durdur
            if (cmbSeanslar.SelectedValue == null || !(cmbSeanslar.SelectedValue is int))
                return;

            int secilenSeansID = (int)cmbSeanslar.SelectedValue;

            // 2. Veritabanına bağlanıp bu seansa ait biletleri çek
            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                string sorgu = "SELECT KoltukNo FROM Biletler WHERE SeansID = @SeansID";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@SeansID", secilenSeansID);

                baglanti.Open();

                // SqlDataReader, verileri satır satır okuyan süper hızlı bir nesnedir
                SqlDataReader okuyucu = cmd.ExecuteReader();

                while (okuyucu.Read())
                {
                    string doluKoltuk = okuyucu["KoltukNo"].ToString();

                    // 3. Ekrandaki butonları gez, SQL'den gelen dolu koltuğu bul ve KIRMIZIYA boya!
                    foreach (Control ctrl in pnlKoltuklar.Controls)
                    {
                        if (ctrl is Button && ctrl.Text == doluKoltuk)
                        {
                            ctrl.BackColor = Color.Crimson; // Kırmızı renk
                            ctrl.Enabled = false; // Tıklanmasını (satılmasını) engelle
                            break;
                        }
                    }
                }
            }
        }

        // =========================================================
        // YENİ EKLENEN METOT: DATAGRIDVIEW İÇİN BİLETLERİ LİSTELEME
        // =========================================================
        private void SatilanBiletleriListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                string sorgu = @"
                    SELECT 
                        M.Ad + ' ' + M.Soyad AS [Müşteri],
                        F.FilmAdi AS [Film],
                        Sal.SalonAdi AS [Salon],
                        CONVERT(varchar, Sea.SeansSaati, 108) AS [Saat],
                        B.KoltukNo AS [Koltuk]
                    FROM Biletler B
                    INNER JOIN Musteriler M ON B.MusteriID = M.MusteriID
                    INNER JOIN Seanslar Sea ON B.SeansID = Sea.SeansID
                    INNER JOIN Filmler F ON Sea.FilmID = F.FilmID
                    INNER JOIN Salonlar Sal ON Sea.SalonID = Sal.SalonID";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Tasarımda eklediğin dgvBiletler nesnesine veriyi bağla
                dgvBiletler.DataSource = dt;
            }
        }

        // Designer hatası için boş metotlar
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblSecilenKoltuk_Click(object sender, EventArgs e) { }
        private void txtAd_TextChanged(object sender, EventArgs e) { }
        private void dgvBiletler_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}