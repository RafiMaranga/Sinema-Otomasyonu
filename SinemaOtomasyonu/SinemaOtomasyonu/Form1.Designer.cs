namespace SinemaOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        /// <param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        /// içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbFilmler = new System.Windows.Forms.ComboBox();
            this.cmbSeanslar = new System.Windows.Forms.ComboBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.btnBiletSat = new System.Windows.Forms.Button();
            this.pnlKoltuklar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSecilenKoltuk = new System.Windows.Forms.Label();
            this.dgvBiletler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBiletler)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbFilmler
            // 
            this.cmbFilmler.FormattingEnabled = true;
            this.cmbFilmler.Location = new System.Drawing.Point(19, 12);
            this.cmbFilmler.Name = "cmbFilmler";
            this.cmbFilmler.Size = new System.Drawing.Size(359, 24);
            this.cmbFilmler.TabIndex = 0;
            this.cmbFilmler.SelectedIndexChanged += new System.EventHandler(this.cmbFilmler_SelectedIndexChanged);
            // 
            // cmbSeanslar
            // 
            this.cmbSeanslar.FormattingEnabled = true;
            this.cmbSeanslar.Location = new System.Drawing.Point(19, 42);
            this.cmbSeanslar.Name = "cmbSeanslar";
            this.cmbSeanslar.Size = new System.Drawing.Size(359, 24);
            this.cmbSeanslar.TabIndex = 1;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(19, 85);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(170, 22);
            this.txtAd.TabIndex = 2;
            this.txtAd.TextChanged += new System.EventHandler(this.txtAd_TextChanged);
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(206, 85);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(172, 22);
            this.txtSoyad.TabIndex = 3;
            // 
            // btnBiletSat
            // 
            this.btnBiletSat.Location = new System.Drawing.Point(99, 125);
            this.btnBiletSat.Name = "btnBiletSat";
            this.btnBiletSat.Size = new System.Drawing.Size(206, 23);
            this.btnBiletSat.TabIndex = 4;
            this.btnBiletSat.Text = "Bilet Sat";
            this.btnBiletSat.UseVisualStyleBackColor = true;
            this.btnBiletSat.Click += new System.EventHandler(this.btnBiletSat_Click);
            // 
            // pnlKoltuklar
            // 
            this.pnlKoltuklar.Location = new System.Drawing.Point(488, 12);
            this.pnlKoltuklar.Name = "pnlKoltuklar";
            this.pnlKoltuklar.Size = new System.Drawing.Size(286, 304);
            this.pnlKoltuklar.TabIndex = 5;
            this.pnlKoltuklar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKoltuklar_Paint);
            // 
            // lblSecilenKoltuk
            // 
            this.lblSecilenKoltuk.AutoSize = true;
            this.lblSecilenKoltuk.Location = new System.Drawing.Point(608, 319);
            this.lblSecilenKoltuk.Name = "lblSecilenKoltuk";
            this.lblSecilenKoltuk.Size = new System.Drawing.Size(89, 16);
            this.lblSecilenKoltuk.TabIndex = 6;
            this.lblSecilenKoltuk.Text = "Koltuk Seçiniz";
            this.lblSecilenKoltuk.Click += new System.EventHandler(this.lblSecilenKoltuk_Click);
            // 
            // dgvBiletler
            // 
            this.dgvBiletler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBiletler.Location = new System.Drawing.Point(12, 348);
            this.dgvBiletler.Name = "dgvBiletler";
            this.dgvBiletler.RowHeadersWidth = 51;
            this.dgvBiletler.RowTemplate.Height = 24;
            this.dgvBiletler.Size = new System.Drawing.Size(738, 194);
            this.dgvBiletler.TabIndex = 7;
            this.dgvBiletler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBiletler_CellContentClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 554);
            this.Controls.Add(this.dgvBiletler);
            this.Controls.Add(this.lblSecilenKoltuk);
            this.Controls.Add(this.pnlKoltuklar);
            this.Controls.Add(this.btnBiletSat);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.cmbSeanslar);
            this.Controls.Add(this.cmbFilmler);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBiletler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbFilmler;
        private System.Windows.Forms.ComboBox cmbSeanslar;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Button btnBiletSat;
        private System.Windows.Forms.FlowLayoutPanel pnlKoltuklar;
        private System.Windows.Forms.Label lblSecilenKoltuk;

        private void pnlKoltuklar_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            // Eğer özel bir çizim yapılmayacaksa, bu metodu boş bırakabilirsiniz.
        }

        private System.Windows.Forms.DataGridView dgvBiletler;
    } // Form1 sınıfını kapatan parantez
} // SinemaOtomasyonu namespace'ini kapatan parantez