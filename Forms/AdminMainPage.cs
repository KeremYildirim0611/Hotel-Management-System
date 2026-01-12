using Hotel_Management_System.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System.Forms
{

    public partial class AdminMainPage : Form
    {
        private string _currentRole;
        private string _currentUsername;
        private Guna.UI2.WinForms.Guna2Button currentButton;

        private void ButonuAktifYap(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != null)
                {
                    currentButton.FillColor = Color.CornflowerBlue;
                    currentButton.ForeColor = Color.White;
                }

                currentButton = (Guna.UI2.WinForms.Guna2Button)btnSender;
                currentButton.FillColor = Color.ForestGreen; // Aktif renk
                currentButton.ForeColor = Color.White;
            }
        }

        public AdminMainPage(string role, string username)
        {
            InitializeComponent();
            _currentRole = role;
            _currentUsername = username;

            if (_currentRole != "Admin")
            {
                MessageBox.Show("Yetkisiz erişim!");
                this.Close();
            }
            ButonuAktifYap(btnAnasayfa);
            panelAnasyafa.Visible = true;
            panelAnasyafa.BringToFront();
            
        }

        private void btnAnasayfa_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelAnasyafa.Visible = true;
            panelAnasyafa.BringToFront();
            pictureHome.Visible = true;
            pictureHome.BringToFront();
        }

        // 1. SOL MENÜ BUTONU (Kullanıcı Yönetimi)
        private void btnKullaniciYonetimi_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelKullaniciYonetimi.Visible = true;
            panelKullaniciYonetimi.BringToFront();

            // Listeyi Doldur
            KullaniciListesiniYenile();
        }

        // YARDIMCI METOT: Listeyi Yenile
        private void KullaniciListesiniYenile()
        {
            dgvUsers.DataSource = DatabaseHelper.GetAllUsers();

            // ID sütununu gizleyelim, kafa karıştırmasın (Arka planda lazım)
            if (dgvUsers.Columns.Contains("Id"))
                dgvUsers.Columns["Id"].Visible = false;
        }

        // 2. TABLODAN SEÇME İŞLEMİ (Satıra Tıklayınca Kutular Dolsun)
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa tıklarsa hata vermesin
            if (e.RowIndex < 0) return;

            // Tıklanan satırı yakala
            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            // 1. GİZLİ ID'Yİ SAKLA (En önemlisi bu!)
            // Tablonda ID sütununun adı "Id" veya "ID" olmalı. (SQL sorgunda 'SELECT Id...' demiştik)
            lblSelectedId.Text = row.Cells["Id"].Value.ToString();

            // 2. Kutuları Doldur
            txtUsername.Text = row.Cells["Username"].Value.ToString();

            // Yetkiyi ComboBox'a getir
            string yetki = row.Cells["Role"].Value.ToString();
            cmbRole.SelectedItem = yetki; // Veya cmbRole.Text = yetki;

            // Şifre kutusunu temizle (Güvenlik gereği şifre getirilmez)
            txtPassword.Clear();
            txtPassword.PlaceholderText = "Değiştirmek için yazın...";
        }

        // 3. EKLEME BUTONU
        private void btnEkle_Click(object sender, EventArgs e)
        {
            // 1. Boş Alan Kontrolü
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Kullanıcı Adı, Şifre ve Yetki alanlarını doldurunuz.");
                return;
            }

            // 2. ADMİN İÇİN OLAN (3 parametreli) METODU ÇAĞIRIYORUZ
            // (İsim, Şifre, SEÇİLEN YETKİ)
            bool sonuc = DatabaseHelper.RegisterUser(txtUsername.Text, txtPassword.Text, cmbRole.Text);

            if (sonuc)
            {
                MessageBox.Show("Personel başarıyla eklendi.", "Başarılı");
                KullaniciListesiniYenile(); // Listeyi güncelle
                FormuTemizle(); // Kutuları boşalt
            }
            else
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor veya bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. GÜNCELLEME BUTONU
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // 1. Bir satır seçilmiş mi? (Gizli ID boş mu?)
            if (lblSelectedId.Text == "" || lblSelectedId.Text == "0")
            {
                MessageBox.Show("Lütfen listeden güncellenecek personeli seçiniz.");
                return;
            }

            // 2. ID'yi al
            int id = Convert.ToInt32(lblSelectedId.Text);

            // 3. Veritabanına gönder
            // (Şifre kutusu boşsa şifreyi ellemez, doluysa değiştirir)
            bool sonuc = DatabaseHelper.UpdateUser(id, txtUsername.Text, cmbRole.Text, txtPassword.Text);

            if (sonuc)
            {
                MessageBox.Show("Kullanıcı başarıyla güncellendi.");
                KullaniciListesiniYenile(); // Listeyi tazele
                FormuTemizle(); // Kutuları boşalt
            }
            else
            {
                MessageBox.Show("Güncelleme başarısız.");
            }
        }

        // 5. SİLME BUTONU
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lblSelectedId.Text == "")
            {
                MessageBox.Show("Lütfen silinecek personeli seçiniz.");
                return;
            }

            if (MessageBox.Show("Bu personeli silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(lblSelectedId.Text);
                bool sonuc = DatabaseHelper.DeleteUser(id);

                if (sonuc)
                {
                    MessageBox.Show("Personel silindi.");
                    KullaniciListesiniYenile();
                    FormuTemizle();
                }
            }
        }

        // 6. TEMİZLEME BUTONU
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            lblSelectedId.Text = "";
            txtPassword.PlaceholderText = "Şifre";
        }

      
        private void btnÇıkış_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                LoginPage loginPage = new LoginPage();
                loginPage.Show();

                this.Hide();
            }
        }

        private void btnOdaYonetimi_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelOdaYönetimi.Visible = true;
            panelOdaYönetimi.BringToFront(); // En öne getir

            // Listeyi yükle
            OdaListesiniYenile();
        }

        // --- ODA YÖNETİMİ PANELİ İŞLEMLERİ ---

        // 1. Listeyi Yenileme Metodu
        private void OdaListesiniYenile()
        {
            
            dgvOdalar.DataSource = DatabaseHelper.GetAllRooms();
            if (dgvOdalar.Columns.Contains("Id"))
            {
                dgvOdalar.Columns["Id"].Visible = false;
            }
        }

        private void dgvOdalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvOdalar.Rows[e.RowIndex].IsNewRow) return;
           

            try
            {
                DataRowView satir = (DataRowView)dgvOdalar.Rows[e.RowIndex].DataBoundItem;

                lblId.Text = satir["Id"].ToString();             // Id
                txtOda.Text = satir["RoomNumber"].ToString();  // RoomNumber
                txtFiyat.Text = satir["Price"].ToString();       // Price
                cmbOdaTipi.Text = satir["RoomType"].ToString();  // RoomType
                cmbDurum.Text = satir["Status"].ToString();    //Status
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekme hatası: " + ex.Message);
            }
        }
        private void dgvRezervasyonlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Satırın geçerli olup olmadığını kontrol et
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRezervasyonlar.Rows[e.RowIndex];

                // "Durum" sütunundaki veriyi al (Sütun adı veritabanında 'Durum' idi)
                // Eğer hata verirse veritabanındaki adı kontrol et
                string durum = row.Cells["Durum"].Value?.ToString();

                // Renklendirme Mantığı
                if (durum == "Rezervasyon") // Henüz gelmedi
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (durum == "Check-In" || durum == "Giris") // Giriş yapmış
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (durum == "Check-Out" || durum == "Cikis") // Çıkış yapmış
                {
                    row.DefaultCellStyle.BackColor = Color.Salmon; // Kırmızımsı
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        private void dgvOdalar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Satırın geçerli olup olmadığını kontrol et
            if (e.RowIndex >= 0)
            {
                // O anki satırı al
                DataGridViewRow row = dgvOdalar.Rows[e.RowIndex];

                string durum = row.Cells["Status"].Value?.ToString();

                // Durum boşsa işlem yapma
                if (string.IsNullOrEmpty(durum)) return;

                // --- RENKLENDİRME MANTIĞI ---

                if (durum == "Boş")
                {
                    // Boş Odalar: Yeşil (Güvenli/Müsait)
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (durum == "Dolu")
                {
                    // Dolu Odalar: Kırmızı (Dikkat/Meşgul)
                    row.DefaultCellStyle.BackColor = Color.Salmon;
                    row.DefaultCellStyle.ForeColor = Color.White; // Yazı beyaz olsun ki okunsun
                }
               
                else if (durum == "Tadilat")
                {
                    // Tadilattaki Odalar: Gri (Kullanım Dışı)
                    row.DefaultCellStyle.BackColor = Color.Orange;
                    row.DefaultCellStyle.ForeColor = Color.Black; // Yazı koyu kırmızı
                }
            }
        }

        // 3. ODA EKLE BUTONU
        private void btnOdaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Boş alan kontrolü
                if (txtOda.Text == "" || txtFiyat.Text == "")
                {
                    MessageBox.Show("Lütfen oda numarası ve fiyat giriniz.");
                    return;
                }

                int odaNo = Convert.ToInt32(txtOda.Text);
                decimal fiyat = Convert.ToDecimal(txtFiyat.Text);
                string tip = cmbOdaTipi.Text;
                string durum = cmbDurum.Text;

                // DatabaseHelper'daki AddRoom metodunu çağır
                if (DatabaseHelper.AddRoom(odaNo, tip, fiyat, durum))
                {
                    MessageBox.Show("Oda başarıyla eklendi.");
                    OdaListesiniYenile();
                    OdaFormunuTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // 4. ODA SİL BUTONU
        private void btnOdaSil_Click(object sender, EventArgs e)
        {
            if (lblId.Text == "")
            {
                MessageBox.Show("Lütfen silinecek odayı listeden seçiniz.");
                return;
            }

            if (MessageBox.Show("Bu odayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(lblId.Text);
                DatabaseHelper.DeleteRoom(id);
                OdaListesiniYenile();
                OdaFormunuTemizle();
                MessageBox.Show("Oda silindi.");
            }
        }

        // 5. ODA GÜNCELLE BUTONU (Temizlikten Boşa Çıkarmak İçin Burası Kullanılır)
        private void btnOdaGuncelle_Click(object sender, EventArgs e)
        {
            // 1. ÖNEMLİ KONTROL: ID seçili mi?
            // Eğer grid hatasından dolayı ID gelmediyse program burada durur, patlamaz.
            if (string.IsNullOrEmpty(lblId.Text))
            {
                MessageBox.Show("Lütfen önce listeden güncellenecek odayı seçiniz.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(lblId.Text);
                int odaNo = Convert.ToInt32(txtOda.Text);
                decimal fiyat = Convert.ToDecimal(txtFiyat.Text);
                string tip = cmbOdaTipi.Text;
                string durum = cmbDurum.Text;

                if (DatabaseHelper.UpdateRoom(id, odaNo, tip, fiyat, durum))
                {
                    OdaFormunuTemizle();
                    MessageBox.Show("Oda başarıyla güncellendi.");
                    OdaListesiniYenile(); // Listeyi yenile
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message + "\n(Fiyat kısmına sadece sayı giriniz.)");
            }
        }
        // 6. TEMİZLE BUTONU
        private void btnFormuTemizle_Click(object sender, EventArgs e)
        {
            OdaFormunuTemizle();
        }

        void OdaFormunuTemizle()
        {
            cmbOdaTipi.SelectedIndex = -1;
            cmbDurum.SelectedIndex = -1; // Varsayılan Boş olsun
            txtOda.Clear();
            txtFiyat.Clear();
            lblId.Text = "";
            cmbOdaTipi.SelectedIndex = -1;
            cmbDurum.SelectedIndex = -1; // Varsayılan Boş olsun
        }

        private void dgvOdalar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvOdalar.ClearSelection();
        }

        // --- REZERVASYON PANELİ KODLARI ---

        // 1. PANELİ AÇAN BUTON (Menüdeki butona çift tıkla bunu yaz)
        private void btnMenuRezervasyon_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelOdaYönetimi.Visible = false;
            panelRezervasyon.Visible = true;
            panelRezervasyon.BringToFront();

            // Listeleri Yükle
            SayfayiYenile();
        }

        // 2. YARDIMCI METOT: Sayfayı ve Listeleri Yeniler
        void SayfayiYenile()
        {
            // A) Boş Odaları ComboBox'a doldur
            cmbBosOdalar.DataSource = DatabaseHelper.GetEmptyRooms();
            cmbBosOdalar.DisplayMember = "RoomNumber";
            cmbBosOdalar.SelectedIndex = -1;

            // B) Mevcut Rezervasyonları Grid'e doldur
            dgvRezervasyonlar.DataSource = DatabaseHelper.GetReservations();

            // ID sütununu gizle
            if (dgvRezervasyonlar.Columns.Contains("Id"))
                dgvRezervasyonlar.Columns["Id"].Visible = false;

            // --- YENİ EKLENEN KISIM: TARİHLERİ AYARLA ---
            dtpGiris.Value = DateTime.Now;            // Giriş Tarihi = Bugün
            dtpCikis.Value = DateTime.Now.AddDays(1); // Çıkış Tarihi = Yarın (En az 1 gün olsun)

            // Fiyatı da sıfırla
            lblFiyat.Text = "0 TL";
        }

        // 3. FİYAT HESAPLAMA (Tarih veya Oda değişince çalışacak)
        // NOT: Bu metodu cmbBosOdalar_SelectedIndexChanged ve dtpCikis_ValueChanged olaylarına bağlamalısın!
        void FiyatHesapla()
        {
            try
            {
                if (cmbBosOdalar.Text != "" && dtpCikis.Value > dtpGiris.Value)
                {
                    // Gün sayısını bul
                    int gun = (int)(dtpCikis.Value - dtpGiris.Value).TotalDays;
                    if (gun == 0) gun = 1;

                    // Odanın fiyatını çek
                    int odaNo = Convert.ToInt32(cmbBosOdalar.Text);
                    decimal gunlukFiyat = DatabaseHelper.GetRoomPrice(odaNo);

                    // Çarp ve yazdır
                    lblFiyat.Text = (gun * gunlukFiyat).ToString() + " TL";
                }
            }
            catch { }
        }

        // Bu olayları oluşturup içine FiyatHesapla() yazman lazım:
        private void cmbBosOdalar_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiyatHesapla();
        }
        private void dtpCikis_ValueChanged(object sender, EventArgs e)
        {
            FiyatHesapla();
        }

        // 4. KAYDET BUTONU
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbBosOdalar.Text == "" || txtAd.Text == "" || txtTel.Text == "")
            {
                MessageBox.Show("Lütfen tüm bilgileri doldurunuz.");
                return;
            }

            try
            {
                string ad = txtAd.Text;
                string tel = txtTel.Text;
                int odaNo = Convert.ToInt32(cmbBosOdalar.Text);
                DateTime giris = dtpGiris.Value;
                DateTime cikis = dtpCikis.Value;

                // Fiyatı tekrar hesapla (garanti olsun)
                decimal fiyat = Convert.ToDecimal(lblFiyat.Text.Replace(" TL", ""));

                if (DatabaseHelper.AddReservation(ad, tel, odaNo, giris, cikis, fiyat))
                {
                    MessageBox.Show("Rezervasyon oluşturuldu!");

                    // Kutuları temizle
                    txtAd.Clear(); txtTel.Clear(); lblFiyat.Text = "0 TL";

                    // Listeleri güncelle (Oda artık dolu olduğu için listeden gitmeli)
                    SayfayiYenile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // 5. İPTAL BUTONU
        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal edilecek satırı seçiniz.");
                return;
            }

            if (MessageBox.Show("Rezervasyonu iptal etmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Grid'den ID ve Oda No'yu al (Gizli ID yöntemini kullanıyoruz)
                DataRowView satir = (DataRowView)dgvRezervasyonlar.SelectedRows[0].DataBoundItem;
                int id = Convert.ToInt32(satir["Id"]);
                int odaNo = Convert.ToInt32(satir["RoomNumber"]);

                if (DatabaseHelper.CancelReservation(id, odaNo))
                {
                    MessageBox.Show("İptal edildi. Oda boşa çıktı.");
                    SayfayiYenile(); // Listeleri güncelle
                }
            }
        }

        private void dgvRezervasyonlar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRezervasyonlar.ClearSelection();
        }

        // --- MÜŞTERİLER PANELİ KODLARI ---

        // 1. MENÜ BUTONU (Müşteriler butonuna çift tıkla bunu yaz)
        private void btnMenuMusteriler_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelMusteriler.Visible = true;
            panelMusteriler.BringToFront();

            // Listeyi Getir
            MusteriListesiniGetir();
        }

        // 2. LİSTELEME METODU
        void MusteriListesiniGetir()
        {
            // Verileri çek
            dgvMusteriler.DataSource = DatabaseHelper.GetUniqueCustomers();

            // Başlıkları Türkçeleştir
            if (dgvMusteriler.Columns.Contains("CustomerName"))
                dgvMusteriler.Columns["CustomerName"].HeaderText = "Adı Soyadı";

            if (dgvMusteriler.Columns.Contains("Phone"))
                dgvMusteriler.Columns["Phone"].HeaderText = "Telefon";

            if (dgvMusteriler.Columns.Contains("ZiyaretSayisi"))
                dgvMusteriler.Columns["ZiyaretSayisi"].HeaderText = "Toplam Konaklama";

            if (dgvMusteriler.Columns.Contains("SonGiris"))
                dgvMusteriler.Columns["SonGiris"].HeaderText = "Son Ziyaret Tarihi";
        }

        // 3. ARAMA YAPMA (TextBox'ın 'TextChanged' olayına çift tıkla)
        // Bu sayede her harfe bastığında liste filtrelenir.
        private void txtMusteriAra_TextChanged(object sender, EventArgs e)
        {
            // Veritabanından gelen tabloyu al
            DataTable dt = DatabaseHelper.GetUniqueCustomers();

            // Filtreleme Aracı (DataView) oluştur
            DataView dv = dt.DefaultView;

            // SQL benzeri filtre yazıyoruz: Adı VEYA Telefonu aranan kelimeyi içeriyorsa getir.
            dv.RowFilter = string.Format("CustomerName LIKE '%{0}%' OR Phone LIKE '%{0}%'", txtMusteriAra.Text);

            // Filtrelenmiş halini tabloya bas
            dgvMusteriler.DataSource = dv;
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa tıklandıysa geç
            if (e.RowIndex < 0) return;

            try
            {
                // 1. Tıklanan satırdaki Müşteri Adı ve Telefonunu al
                string ad = dgvMusteriler.Rows[e.RowIndex].Cells["CustomerName"].Value.ToString();
                string tel = dgvMusteriler.Rows[e.RowIndex].Cells["Phone"].Value.ToString();

                // 2. O kişiye ait geçmişi veritabanından çek ve alttaki tabloya bas
                dgvMusteriGecmisi.DataSource = DatabaseHelper.GetCustomerHistory(ad, tel);

                // (İsteğe bağlı) Label'ı güncelle
                // lblGecmisBaslik.Text = ad + " İsimli Müşterinin Geçmişi"; 
            }
            catch (Exception)
            {
                // Hata olursa (boş satır vs.) sessizce geç
            }
        }

        private void dgvMusteriler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvMusteriler.ClearSelection();
        }

        private void txtRezervasyonAra_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = dgvRezervasyonlar.DataSource as DataTable; // Tablo adın neyse onu yaz

            if (dt != null)
            {
                // CustomerName sütununda arama yap (Büyük/Küçük harf duyarlılığı olmadan)
                dt.DefaultView.RowFilter = string.Format("CustomerName LIKE '%{0}%'", txtRezervasyonAra.Text);
            }
        }

        private void txtOdaAra_TextChanged(object sender, EventArgs e)
        {
            // Tablonun veri kaynağını al
            DataTable dt = dgvOdalar.DataSource as DataTable;

            if (dt != null)
            {
                // Filtreleme: Oda Numarası (Sayı olduğu için yazıya çevirip arıyoruz) 
                // VEYA Durumu (Boş/Dolu) arıyoruz.
                string aranan = txtOdaAra.Text;

                // Bu kod: RoomNumber sütununu yazıya çevirir ve arar, YA DA Status sütununda arar.
                dt.DefaultView.RowFilter = string.Format("Convert(RoomNumber, 'System.String') LIKE '%{0}%' OR Status LIKE '%{0}%'", aranan);
            }
        }

        private void txtMusteriAraAdmin_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = dgvMusteriler.DataSource as DataTable;

            if (dt != null)
            {
                // İsimde VEYA Telefonda arama yap
                // Örnek: '532' yazarsan hem telefonu 532 olanlar hem isminde 532 geçenler gelir.
                string aranan = txtMusteriAra.Text;

                dt.DefaultView.RowFilter = string.Format("CustomerName LIKE '%{0}%' OR Phone LIKE '%{0}%'", aranan);
            }
        }

        // Parametreli Listeleme Metodu (AKILLI VERSİYON)
        // 'filtrele' değişkeni false gelirse hepsini, true gelirse tarih aralığını getirir.
        void OdemeleriListele(bool filtrele = false)
        {
            try
            {
                DataTable dt;

                if (filtrele == true)
                {
                    // Eğer TRUE ise: Tarih kutularındaki değerleri al ve filtrele
                    // GetPaymentsByDate metodu tarih beklediği için hata vermez
                    DateTime baslangic = dtpBaslangic.Value;
                    DateTime bitis = dtpBitis.Value;
                    dt = DatabaseHelper.GetPaymentsByDate(baslangic, bitis);
                }
                else
                {
                    // Eğer FALSE ise: Veritabanındaki HER ŞEYİ getiren diğer metodu çağır
                    // GetPaymentRecords parametre istemez, o yüzden hata vermez
                    dt = DatabaseHelper.GetPaymentRecords();
                }

                // --- Buradan sonrası standart gösterme işlemleri ---
                dgvOdemeler.DataSource = dt;
                dgvOdemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // ID sütununu gizle
                if (dgvOdemeler.Columns.Contains("Id"))
                    dgvOdemeler.Columns["Id"].Visible = false;

                // Ekrana Toplam Tutarı Yazdır
                decimal genelToplam = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Tutar"] != DBNull.Value)
                    {
                        genelToplam += Convert.ToDecimal(row["Tutar"]);
                    }
                }
                lblToplamCiro.Text = genelToplam.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme Hatası: " + ex.Message);
            }
        }

        private void btnOdemeler_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelOdemeler.Visible = true;
            panelOdemeler.BringToFront();

            // Listeyi ve Parayı Getir
            OdemeleriListele();
        }

        private void btnKazanciHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Tarihleri Kutulardan Al
                // dtpBaslangic ve dtpBitis senin takvim kutularının adı olmalı.
                DateTime baslangic = dtpBaslangic.Value.Date;
                DateTime bitis = dtpBitis.Value.Date;

                // 2. DatabaseHelper'dan Filtreli Veriyi Çek
                DataTable dt = DatabaseHelper.GetPaymentsByDate(baslangic, bitis);

                // 3. Tabloyu Güncelle
                dgvOdemeler.DataSource = dt;
                dgvOdemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvOdemeler.Columns.Contains("Id")) dgvOdemeler.Columns["Id"].Visible = false;

                // 4. Yeni Ciroyu Hesapla (Sadece gelen satırları topla)
                decimal filtrelenmisToplam = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Tutar"] != DBNull.Value)
                    {
                        filtrelenmisToplam += Convert.ToDecimal(row["Tutar"]);
                    }
                }

                // 5. Ekrana Yazdır
                lblToplamCiro.Text = filtrelenmisToplam.ToString("C2");

                // Kullanıcıya küçük bir bilgi ver (İsteğe bağlı)
                // MessageBox.Show($"{dt.Rows.Count} adet kayıt bulundu.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filtreleme Hatası: " + ex.Message);
            }
        }

        void RaporlariHazirla()
        {
            // Guna Grafik Ayarları (İsteğe Bağlı)
            gunaChartOdalar.Title.Text = "Oda Doluluk Durumu";
            gunaChartOdalar.Legend.Position = Guna.Charts.WinForms.LegendPosition.Right; // Açıklamalar sağda olsun

            gunaChartGelir.Title.Text = "Ödeme Yöntemi Analizi";
            gunaChartGelir.YAxes.GridLines.Display = false; // Arkadaki çizgileri kaldır (Daha temiz görünür)
            // --- 1. GRAFİK: ODA DOLULUK (PASTA - PIE CHART) ---
            DataTable dtOdalar = DatabaseHelper.GetRoomStatusData();

            // Önce temizle (Eski dilimler gitsin)
            datasetOdaDurumu.DataPoints.Clear();

            // Verileri ekle
            foreach (DataRow row in dtOdalar.Rows)
            {
                string durum = row["Status"].ToString();
                int sayi = Convert.ToInt32(row["Sayi"]);

                // Guna'da veri ekleme: (Etiket, Değer)
                // Label: "Dolu", Value: 5
                var point = new Guna.Charts.WinForms.LPoint(durum, sayi);
                datasetOdaDurumu.DataPoints.Add(point);
            }

            // Grafiği yenile (Çizdir)
            gunaChartOdalar.Update();


            // --- 2. GRAFİK: GELİR ANALİZİ (SÜTUN - BAR CHART) ---
            DataTable dtGelir = DatabaseHelper.GetIncomeByMethod();

            // Önce temizle
            datasetGelir.DataPoints.Clear();
            datasetGelir.Label = "İşlem Tutarı";

            foreach (DataRow row in dtGelir.Rows)
            {
                string yontem = row["PaymentMethod"].ToString();
                if (string.IsNullOrEmpty(yontem)) yontem = "Diğer";

                double tutar = Convert.ToDouble(row["Toplam"]); // Guna double sever

                // Veri ekle
                var point = new Guna.Charts.WinForms.LPoint(yontem, tutar);
                datasetGelir.DataPoints.Add(point);
            }

            // Grafiği yenile
            gunaChartGelir.Update();

            // --- 3. GRAFİK: AYLIK KAZANÇ ANALİZİ ---
            DataTable dtAylik = DatabaseHelper.GetMonthlyIncome();

            // Önce temizle
            datasetAylik.DataPoints.Clear();

            foreach (DataRow row in dtAylik.Rows)
            {
                // Veritabanından gelen Ay bilgisini al (Örn: "2025-12")
                string ay = row["Ay"].ToString();

                // O ayki toplam parayı al
                double tutar = Convert.ToDouble(row["ToplamKazanc"]);

                // Grafiğe nokta ekle
                // X ekseni: Aylar, Y ekseni: Para
                var point = new Guna.Charts.WinForms.LPoint(ay, tutar);
                datasetAylik.DataPoints.Add(point);
            }

            // Grafiğe renk ve stil ayarı (İsteğe bağlı)
            chartAylikKazanc.Title.Text = "Aylık Ciro Grafiği";
            chartAylikKazanc.YAxes.GridLines.Display = false; // Çizgileri kaldır, sade olsun

            // Grafiği çizdir
            chartAylikKazanc.Update();
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelRaporlar.Visible = true;
            panelRaporlar.BringToFront();

            // Grafikleri Çizdir
            try
            {
                RaporlariHazirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Grafik yüklenirken hata: " + ex.Message);
            }
        }
    }
}
