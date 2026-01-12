using Hotel_Management_System.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System.Forms
{
    public partial class UserMainPage : Form
    {
        private string _role;
        private string _currentUsername;
        string _eskiAd = "";
        string _eskiTel = "";
        private Guna.UI2.WinForms.Guna2Button currentButton;

        private void ButonuAktifYap(object btnSender)
        {
            if (btnSender != null)
            {
                // 1. ADIM: Eğer halihazırda seçili bir buton varsa, onu ESKİ MAVİ RENGİNE döndür
                if (currentButton != null)
                {
                    currentButton.FillColor = Color.CornflowerBlue;
                    currentButton.ForeColor = Color.White;
                }

                // 2. ADIM: Yeni tıklanan butonu hafızaya al
                currentButton = (Guna.UI2.WinForms.Guna2Button)btnSender;

                // 3. ADIM: Yeni butonu KOYU KIRMIZI yap
                currentButton.FillColor = Color.ForestGreen; // Aktif renk
                currentButton.ForeColor = Color.White;
            }
        }


        public UserMainPage(string role , string kullaniciAdi)
        {
            InitializeComponent();
            _role = role;
            _currentUsername = kullaniciAdi;

            this.Load += UserMainPage_Load;
        }

        private void UserMainPage_Load(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void ShowHome()
        {
            ButonuAktifYap(btnAnasayfa);
            panelAnasayfa.Visible = true;
            panelAnasayfa.BringToFront();
        }

        private void HideAllPanels()
        {
            panelCustomer.Visible = false;
            panelRezervasyon.Visible = false;
            pictureHome.Visible = false;
            dgvRooms.Visible = false;
            dgvCustomer.Visible = false;
            dgvRezervasyonlar.Visible = false;
            panelCheck.Visible = false;
            panelPayment.Visible = false;   
            panelProfil.Visible = false;
        }



        private void btnOdaDurumu_Click(object sender, EventArgs e)
        {

            ButonuAktifYap(sender);
            panelOdaDurumu.Visible = true;
            panelOdaDurumu.BringToFront();
            dgvRooms.Visible = true;
            dgvRooms.BringToFront();
            dgvRooms.DataSource = DatabaseHelper.GetRooms();
        }

        private void btnAnasayfa_Click(object sender, EventArgs e)
        {
            ShowHome();
            ButonuAktifYap(sender);
        }

        private void dgvRooms_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Tablodaki her satırı tek tek geziyoruz
            foreach (DataGridViewRow row in dgvRooms.Rows)
            {
                var cell = row.Cells["Durum"]; // Önce veritabanı adıyla dene

                if (cell == null) // Bulamazsa
                {
                    // O zaman sütun başlığı "Durum" olanı bulmaya çalış
                    foreach (DataGridViewColumn col in dgvRooms.Columns)
                    {
                        if (col.HeaderText == "Durum")
                        {
                            cell = row.Cells[col.Index];
                            break;
                        }
                    }
                }

                // Eğer hala bulamadıysa (ki bulur), işlemi pas geç
                if (cell == null || cell.Value == null) continue;

                string durum = cell.Value.ToString();

                // Rengi tüm satıra uygula
                if (durum == "Boş")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (durum == "Dolu")
                {
                    row.DefaultCellStyle.BackColor = Color.IndianRed; // Kırmızımsı
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (durum == "Tadilat")
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
            dgvRooms.ClearSelection();
        }

       

        private void btnRezervasyonYap_Click(object sender, EventArgs e)
        {
            // 1. Panelleri Ayarla
            HideAllPanels();
            ButonuAktifYap(sender);
            DataTable dt = DatabaseHelper.GetAvailableRooms();
            cmbRooms.DataSource = dt;
            cmbRooms.DisplayMember = "RoomNumber";
            cmbRooms.ValueMember = "RoomNumber";
            cmbRooms.SelectedIndex = -1;
            panelRezervasyon.Visible = true;
            panelRezervasyon.BringToFront();

            // --- TARİH AYARLAMA (İSİMLER GÜNCELLENDİ: dtCheckIn & dtCheckOut) ---

            // ADIM 1: Önce tüm kısıtlamaları kaldırıyoruz (Hata almamak için şart!)
            dtCheckIn.MinDate = new DateTime(1753, 1, 1);
            dtCheckIn.MaxDate = new DateTime(9998, 12, 31);

            dtCheckOut.MinDate = new DateTime(1753, 1, 1);
            dtCheckOut.MaxDate = new DateTime(9998, 12, 31);

            // ADIM 2: Şimdi bugünü ve yarını rahatça atıyoruz.
            dtCheckIn.Value = DateTime.Now;
            dtCheckOut.Value = DateTime.Now.AddDays(1);

            // ADIM 3: Değerler oturduktan sonra, "Geçmişe Dönüş Yasağını" (MinDate) koyuyoruz.
            dtCheckIn.MinDate = DateTime.Today;
            dtCheckOut.MinDate = DateTime.Today.AddDays(1);
        }

        private void btnRezerveYap_Click(object sender, EventArgs e)
        {
            // --- GÜVENLİK KONTROLÜ ---
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                cmbRooms.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!\n- Ad\n- Telefon\n- Oda", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- TARİH KONTROLÜ ---
            if (dtCheckOut.Value.Date <= dtCheckIn.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi giriş tarihinden sonra olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int secilenOda = Convert.ToInt32(cmbRooms.SelectedValue);

                bool result = DatabaseHelper.MakeReservation(
                    txtCustomerName.Text.Trim(),
                    txtPhone.Text.Trim(),
                    secilenOda,
                    dtCheckIn.Value,
                    dtCheckOut.Value
                );

                if (result)
                {
                    MessageBox.Show("Rezervasyon başarıyla oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // --- HATAYI ÇÖZEN TEMİZLİK BÖLÜMÜ (SIRALAMA KRİTİK) ---

                    // 1. Önce Metin Kutularını Temizle
                    txtCustomerName.Clear();
                    txtPhone.Clear();

                    // 2. Oda Seçimini Yenile
                    DataTable dt = DatabaseHelper.GetAvailableRooms();
                    cmbRooms.DataSource = dt;
                    cmbRooms.DisplayMember = "RoomNumber";
                    cmbRooms.ValueMember = "RoomNumber";
                    cmbRooms.SelectedIndex = -1;

                    // 3. TARİHLERİ SIFIRLAMA (GARANTİLİ YÖNTEM)
                    // Önce tüm kısıtlamaları (Min/Max) kaldırıyoruz.
                    dtCheckIn.MinDate = DateTimePicker.MinimumDateTime;
                    dtCheckIn.MaxDate = DateTimePicker.MaximumDateTime;

                    dtCheckOut.MinDate = DateTimePicker.MinimumDateTime;
                    dtCheckOut.MaxDate = DateTimePicker.MaximumDateTime;

                    // Sonra değerleri atıyoruz (Artık hata veremez)
                    dtCheckIn.Value = DateTime.Now;
                    dtCheckOut.Value = DateTime.Now.AddDays(1);

                    // En son kısıtlamaları geri getiriyoruz
                    try
                    {
                        dtCheckIn.MinDate = DateTime.Today;
                        dtCheckOut.MinDate = DateTime.Today.AddDays(1);
                    }
                    catch { /* Hata olursa yoksay, program çalışsın */ }
                }
                else
                {
                    MessageBox.Show("Rezervasyon kaydedilemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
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

        // 1. MENÜ BUTONU (Müşteriler Sayfasını Açar)
        private void btnMenuMusteriler_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);

            panelCustomer.Visible = true;
            panelCustomer.BringToFront();

            dgvCustomer.Visible = true;
            dgvCustomer.BringToFront();

            // Listeyi Taze Getir
            MusteriListesiniGetir();
        }

        // 2. LİSTELEME METODU (Veritabanından Çeker)
        void MusteriListesiniGetir()
        {
            // Verileri DatabaseHelper'dan çek
            DataTable dt = DatabaseHelper.GetUniqueCustomers();

            // Tabloya bağla
            dgvCustomer.DataSource = dt;

            // Başlıkları Türkçeleştir ve Düzenle
            if (dgvCustomer.Columns.Contains("CustomerName"))
                dgvCustomer.Columns["CustomerName"].HeaderText = "Müşteri Adı";

            if (dgvCustomer.Columns.Contains("Phone"))
                dgvCustomer.Columns["Phone"].HeaderText = "Telefon";

            if (dgvCustomer.Columns.Contains("ZiyaretSayisi"))
                dgvCustomer.Columns["ZiyaretSayisi"].HeaderText = "Top. Ziyaret";

            if (dgvCustomer.Columns.Contains("SonGiris"))
                dgvCustomer.Columns["SonGiris"].HeaderText = "Son Giriş";

            // EĞER DatabaseHelper'da 'SonCikis' eklediysek:
            if (dgvCustomer.Columns.Contains("SonCikis"))
                dgvCustomer.Columns["SonCikis"].HeaderText = "Son Çıkış";

            // Sütunları sığdır
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // 3. ARAMA YAPMA (Optimize Edilmiş Hali) ✨
        // Veritabanına gitmez, eldeki listeyi filtreler. Çok hızlıdır.
        private void txtMusteriAra_TextChanged(object sender, EventArgs e)
        {
            // Tablonun şu anki verisini al
            DataTable dt = dgvCustomer.DataSource as DataTable;

            if (dt != null)
            {
                string aranan = txtMusteriAra.Text.Trim();

                // Filtreleme: İsimde VEYA Telefonda ara
                // "CustomerName" ve "Phone" veritabanından gelen sütun adlarıdır.
                dt.DefaultView.RowFilter = string.Format("CustomerName LIKE '%{0}%' OR Phone LIKE '%{0}%'", aranan);
            }
        }

        // 4. TIKLAMA OLAYI (Seçilen Kişiyi Kutulara Doldur)
        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa tıklanırsa işlem yapma
            if (e.RowIndex < 0) return;

            try
            {
                // Tıklanan satırı al
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];

                // 1. Verileri al (Hata almamak için sütun adı kontrolü yapıyoruz)
                string ad = row.Cells["CustomerName"].Value.ToString();
                string tel = row.Cells["Phone"].Value.ToString();

                // 2. Sağ taraftaki "Bilgileri Güncelle" kutucuklarını doldur
                // (Formundaki TextBox isimleri neyse onları yaz)
                txtEditName.Text = ad;
                txtEditPhone.Text = tel;

                // 3. (Opsiyonel) Eğer altta "Müşteri Geçmişi" tablon varsa onu doldur:
                // dgvMusteriGecmisi.DataSource = DatabaseHelper.GetCustomerHistory(ad, tel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçim hatası: " + ex.Message);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);
            HideAllPanels();
            panelCheck.Visible = true;
            panelCheck.BringToFront();

            // 1. Tablo Ayarlarını Sıfırla ve Yeniden Kur
            dgvRezervasyonlar.Visible = true;
            dgvRezervasyonlar.AutoGenerateColumns = false; // Otomatiği kapa, kontrol bizde olsun
            
            dgvRezervasyonlar.DataSource = DatabaseHelper.GetReservations();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen giriş yapılacak rezervasyonu seçiniz.");
                return;
            }

            DataGridViewRow row = dgvRezervasyonlar.SelectedRows[0];

            string rezervasyonDurum = row.Cells["colDurum"].Value.ToString();

            // 🔴 TEK DOĞRU KONTROL
            if (rezervasyonDurum != "Rezervasyon")
            {
                MessageBox.Show(
                    "Bu kayıt için Check-In yapılamaz.\n" +
                    "Sadece 'Rezervasyon' durumundaki kayıtlar Check-In olabilir.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int rezId = Convert.ToInt32(row.Cells["colId"].Value);
            int odaNo = Convert.ToInt32(row.Cells["colRoomNumber"].Value);

            if (DatabaseHelper.UpdateReservationStatus(rezId, odaNo, "Check-In"))
            {
                MessageBox.Show("Check-In başarılı.");

                dgvRezervasyonlar.DataSource = DatabaseHelper.GetReservations();
                dgvRooms.DataSource = DatabaseHelper.GetRooms();
            }
        }





        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen çıkış yapılacak satırı seçiniz.");
                return;
            }

            // Kullanıcıya "Emin misin?" diye sormak profesyoneldir
            DialogResult cevap = MessageBox.Show("Seçili müşterinin çıkışını (Check-Out) yapmak istiyor musunuz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    DataGridViewRow row = dgvRezervasyonlar.SelectedRows[0];

                    // Sütun isimlerine dikkat (Yukarıdakiyle aynı olmalı)
                    int rezId = Convert.ToInt32(row.Cells["colId"].Value);
                    int odaNo = Convert.ToInt32(row.Cells["colRoomNumber"].Value);

                    // Çıkış işlemini yap (Odayı 'Temiz'e veya 'Boş'a çeker)
                    if (DatabaseHelper.UpdateReservationStatus(rezId, odaNo, "Check-Out"))
                    {
                        MessageBox.Show("Çıkış işlemi yapıldı. Oda artık boş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvRezervasyonlar.DataSource = DatabaseHelper.GetReservations(); // Listeyi Yenile
                        dgvRooms.DataSource = DatabaseHelper.GetRooms();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // 1. HAFIZA KONTROLÜ: Listeden birine tıklanmış mı?
            if (string.IsNullOrEmpty(_eskiAd))
            {
                MessageBox.Show("Lütfen silinecek müşteriyi listeden seçiniz.");
                return;
            }

            // 2. ONAY İSTE 
            DialogResult cevap = MessageBox.Show(
                $"Sayın {_eskiAd} isimli müşteriyi ve oteldeki TÜM GEÇMİŞ KAYITLARINI silmek istediğinize emin misiniz?\n\n(Bu işlem geri alınamaz!)",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    // 3. VERİTABANINDAN SİL (İSİM VE TELEFONA GÖRE)
                    bool sonuc = DatabaseHelper.DeleteCustomerAndHistory(_eskiAd, _eskiTel);

                    if (sonuc)
                    {
                        MessageBox.Show("Müşteri ve tüm geçmiş kayıtları başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 4. TEMİZLİK
                        txtEditName.Clear();
                        txtEditPhone.Clear();
                        _eskiAd = ""; // Hafızayı sıfırla
                        _eskiTel = "";

                        // 5. LİSTEYİ YENİLE
                        dgvCustomer.DataSource = DatabaseHelper.GetUniqueCustomers();
                    }
                    else
                    {
                        MessageBox.Show("Silme işlemi başarısız oldu (Kayıt bulunamadı).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa veya boşluğa tıklanırsa işlem yapma
            if (e.RowIndex < 0 || e.RowIndex >= dgvCustomer.Rows.Count) return;

            try
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];

                // 1. Kutulara Yaz
                // Null kontrolü yaparak hata almayı engelliyoruz
                string ad = row.Cells["CustomerName"].Value != null ? row.Cells["CustomerName"].Value.ToString() : "";
                string tel = row.Cells["Phone"].Value != null ? row.Cells["Phone"].Value.ToString() : "";

                txtEditName.Text = ad;
                txtEditPhone.Text = tel;

                // 2. HAFIZAYA AL 
                _eskiAd = ad;
                _eskiTel = tel;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçim Hatası: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // 1. HAFIZA KONTROLÜ: Listeden seçim yapılmış mı?
            // CellClick olayında doldurduğumuz _eskiAd değişkenini kontrol ediyoruz.
            if (string.IsNullOrEmpty(_eskiAd))
            {
                MessageBox.Show("Lütfen önce listeden güncellenecek müşteriyi seçiniz (Satıra tıklayınız).");
                return;
            }

            // 2. KUTU KONTROLÜ: Yeni veriler girilmiş mi?
            if (string.IsNullOrWhiteSpace(txtEditName.Text) || string.IsNullOrWhiteSpace(txtEditPhone.Text))
            {
                MessageBox.Show("Ad ve Telefon boş bırakılamaz.");
                return;
            }

            try
            {
                // 3. GÜNCELLEME İŞLEMİ (İSME GÖRE)
                // Mantık: "Git veritabanına, ismi '_eskiAd' olanı bul, yeni ismini 'txtEditName.Text' yap."

                // Not: DatabaseHelper.UpdateCustomerInfo metodunun 4 parametre (eskiAd, eskiTel, yeniAd, yeniTel) aldığından emin ol.
                bool sonuc = DatabaseHelper.UpdateCustomerInfo(
                    _eskiAd,                 // Kimi arıyoruz? (Eski Ad)
                    _eskiTel,                // Teyit için (Eski Tel)
                    txtEditName.Text.Trim(), // Yeni Ad
                    txtEditPhone.Text.Trim() // Yeni Tel
                );

                if (sonuc)
                {
                    MessageBox.Show("Müşteri bilgileri ve geçmiş tüm kayıtları başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. LİSTEYİ YENİLE 
                    dgvCustomer.DataSource = DatabaseHelper.GetUniqueCustomers();

                    // 5. TEMİZLİK
                    txtEditName.Clear();
                    txtEditPhone.Clear();
                    _eskiAd = ""; // Hafızayı sıfırla ki yanlışlıkla tekrar basılmasın
                    _eskiTel = "";
                }
                else
                {
                    MessageBox.Show("Güncelleme yapılamadı. (Kayıt bulunamamış olabilir).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);
            HideAllPanels();
            panelPayment.Visible = true;
            panelPayment.BringToFront();

            // Yeni oluşturduğumuz ortak metodu çağırıyoruz
            OdemeSayfasiniYenile();
        }

        // Ekranı temizleyen yardımcı bir metot (Kod tekrarını önlemek için)
        private void OdemeSayfasiniYenile()
        {
            // 1. Olayı Geçici Olarak İptal Et (Hata almamak için çok önemli)
            cmbOdemeOdalar.SelectedIndexChanged -= cmbOdemeOdalar_SelectedIndexChanged;

            // 2. Verileri Veritabanından Tekrar Çek (Ödenen oda artık listede olmamalıysa bu şart)
            DataTable dt = DatabaseHelper.GetOccupiedRooms();
            cmbOdemeOdalar.DataSource = dt;
            cmbOdemeOdalar.DisplayMember = "RoomNumber";
            cmbOdemeOdalar.ValueMember = "RoomNumber";

            // 3. Seçimi Boşa Düşür
            cmbOdemeOdalar.SelectedIndex = -1;

            // 4. Ekrandaki Yazıları Sıfırla
            lblOdemeMusteri.Text = "-";
            lblOdemeGiris.Text = "-";
            lblOdemeCikis.Text = "-";
            lblOdemeFiyat.Text = "";
            lblOdemeGun.Text = "0";
            lblOdemeOdaTutar.Text = "0.00 ₺";
            lblGenelToplam.Text = "0.00 ₺";
            txtEkstraTutar.Text = "0";
            lblGenelToplam.Tag = null;

            // 5. Olayı Tekrar Bağla
            cmbOdemeOdalar.SelectedIndexChanged += cmbOdemeOdalar_SelectedIndexChanged;
        }

        private void btnTutarHesapla_Click(object sender, EventArgs e)
        {
            // 1. GÜVENLİK KONTROLÜ: Label hiç oluşturulmamışsa program çökmesin
            if (lblOdemeOdaTutar == null || lblGenelToplam == null)
            {
                MessageBox.Show("Hata: Tasarım ekranında 'lblOdemeOdaTutar' veya 'lblGenelToplam' isimli etiketler bulunamadı. Lütfen isimleri kontrol edin.");
                return;
            }

            // 2. ODA SEÇİLİ Mİ KONTROLÜ: Eğer tutar yazmıyorsa işlem yapma
            if (string.IsNullOrEmpty(lblOdemeOdaTutar.Text) || lblOdemeOdaTutar.Text == "-" || lblOdemeOdaTutar.Text == "0")
            {
                MessageBox.Show("Lütfen önce listeden dolu bir oda seçiniz.");
                return;
            }

            try
            {
                // 3. GÜVENLİ ÇEVİRME (Parse yerine TryParse kullanıyoruz)
                string temizTutar = lblOdemeOdaTutar.Text.Replace("₺", "").Replace("TL", "").Trim();

                decimal odaTutar = 0;
                bool basarili = decimal.TryParse(temizTutar, out odaTutar);

                if (!basarili)
                {
                    MessageBox.Show("Oda tutarı okunamadı. Lütfen oda seçimini yenileyin.");
                    return;
                }

                // Ekstra Tutarı Al
                decimal ekstra = 0;
                if (!string.IsNullOrEmpty(txtEkstraTutar.Text))
                {
                    decimal.TryParse(txtEkstraTutar.Text, out ekstra);
                }

                // Topla ve Yazdır
                decimal toplam = odaTutar + ekstra;
                lblGenelToplam.Text = toplam.ToString("C2"); // Para birimi formatında yaz
                lblGenelToplam.Tag = toplam; // Sayısal değeri sakla (Ödeme yaparken lazım)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesaplama hatası: " + ex.Message);
            }
        }

        private void btnOdemeYap_Click(object sender, EventArgs e)
        {
            // 1. Hesaplama Yapılmış mı?
            if (lblGenelToplam.Tag == null)
            {
                MessageBox.Show("Lütfen önce 'Hesapla' butonuna basınız.");
                return;
            }

            int odaNo = Convert.ToInt32(cmbOdemeOdalar.SelectedValue);
            string musteriAdi = lblOdemeMusteri.Text;
            decimal tutar = (decimal)lblGenelToplam.Tag;
            string method = rbNakit.Checked ? "Nakit" : "Kredi Kartı";

            // --- KONTROL BAŞLIYOR ---

            // Tek satırda sorguluyoruz: Bu konaklama (giriş) için ödeme var mı?
            bool odemeVar = DatabaseHelper.IsPaymentExistsForActiveStay(odaNo, musteriAdi);

            if (odemeVar)
            {
                MessageBox.Show(
                    $"DİKKAT! Müşteri {musteriAdi} (Oda {odaNo}) mevcut konaklaması için ZATEN ÖDEME YAPMIŞTIR.\n\n" +
                    "Sistem aynı konaklama için ikinci kez ödeme alınmasına izin vermemektedir.",
                    "Ödeme Zaten Alınmış",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);

                // Ekranı temizle ki yanlışlıkla tekrar basamasın
                OdemeSayfasiniYenile();
                return;
            }
            // ------------------------

            // Ödeme Kaydet
            bool sonuc = DatabaseHelper.AddPayment(odaNo, musteriAdi, tutar, method);

            if (sonuc)
            {
                MessageBox.Show("Ödeme başarıyla alındı.");
                OdemeSayfasiniYenile();
            }
            else
            {
                MessageBox.Show("Hata oluştu.");
            }
        }

        private void cmbOdemeOdalar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOdemeOdalar.SelectedIndex != -1)
            {
                try
                {
                    DataRowView row = cmbOdemeOdalar.SelectedItem as DataRowView;

                    // 1. Verileri Güvenli Şekilde Al
                    string musteri = row["CustomerName"].ToString();
                    string girisStr = row["CheckIn"].ToString();   // Boş gelebilir
                    string cikisStr = row["CheckOut"].ToString();  // Boş gelebilir
                    decimal fiyat = Convert.ToDecimal(row["Price"]);

                    // 2. Tarih Dönüşümü (Hata Korumalı)
                    DateTime d1, d2;

                    // Eğer Giriş Tarihi boşsa veya bozuksa, BUGÜN kabul et
                    if (!DateTime.TryParse(girisStr, out d1))
                    {
                        d1 = DateTime.Now;
                    }

                    // Eğer Çıkış Tarihi boşsa, YARIN kabul et (En az 1 gün olsun diye)
                    if (!DateTime.TryParse(cikisStr, out d2))
                    {
                        d2 = DateTime.Now.AddDays(1);
                    }

                    // 3. Ekrana Yazdır
                    lblOdemeMusteri.Text = musteri;
                    lblOdemeGiris.Text = d1.ToShortDateString();
                    lblOdemeCikis.Text = d2.ToShortDateString();
                    lblOdemeFiyat.Text = fiyat.ToString("C2");

                    // 4. Gün Farkını Hesapla
                    TimeSpan fark = d2 - d1;
                    int gunSayisi = fark.Days;

                    // Eğer tarih hatasından dolayı 0 veya negatif çıkarsa en az 1 gün say
                    if (gunSayisi <= 0) gunSayisi = 1;

                    lblOdemeGun.Text = gunSayisi.ToString();

                    // 5. Tutarı Hesapla
                    decimal odaTutar = gunSayisi * fiyat;
                    lblOdemeOdaTutar.Text = odaTutar.ToString("C2");

                    // Toplamı sıfırla
                    lblGenelToplam.Text = "Hesapla'ya Basın";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hesaplama sırasında hata: " + ex.Message);
                }
            }
        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            ButonuAktifYap(sender);
            HideAllPanels();
            panelProfil.Visible = true; // Profil panelinin adı neyse
            panelProfil.BringToFront();

            // 1. Bilgileri Doldur
            lblKullaniciAdi.Text = "Kullanıcı: " + _currentUsername;
            lblYetki.Text = "Yetki Seviyesi: " + _role;

            // 2. Kutuları Temizle
            txtEskiSifre.Clear();
            txtYeniSifre.Clear();
            txtYeniSifreTekrar.Clear();
        }

        private void btnSifreKaydet_Click(object sender, EventArgs e)
        {
            // 1. Boş Alan Kontrolü
            if (string.IsNullOrWhiteSpace(txtEskiSifre.Text) ||
                string.IsNullOrWhiteSpace(txtYeniSifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            // 2. Yeni Şifreler Eşleşiyor mu?
            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                MessageBox.Show("Yeni şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Veritabanında Değiştir
            try
            {
                bool sonuc = DatabaseHelper.ChangePassword(_currentUsername, txtEskiSifre.Text, txtYeniSifre.Text);

                if (sonuc)
                {
                    MessageBox.Show("Şifreniz başarıyla değiştirildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtEskiSifre.Clear();
                    txtYeniSifre.Clear();
                    txtYeniSifreTekrar.Clear();
                }
                else
                {
                    MessageBox.Show("Eski şifrenizi yanlış girdiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnIsimDegistir_Click(object sender, EventArgs e)
        {
            // 1. Boş mu kontrol et
            string yeniAd = txtYeniKullaniciAdi.Text.Trim();
            if (string.IsNullOrWhiteSpace(yeniAd))
            {
                MessageBox.Show("Lütfen geçerli bir kullanıcı adı giriniz.");
                return;
            }

            // 2. Veritabanında Değiştir
            // Şu anki ismimi (_currentUsername) ve yeni ismi gönderiyorum
            bool sonuc = DatabaseHelper.ChangeUsername(_currentUsername, yeniAd);

            if (sonuc)
            {
                MessageBox.Show("Kullanıcı adınız başarıyla değiştirildi!\nYeni Adınız: " + yeniAd, "Başarılı");

                _currentUsername = yeniAd;

                // Ekrandaki etiketi de düzeltelim
                lblKullaniciAdi.Text = "Kullanıcı: " + _currentUsername;

                // Kutuyu temizle
                txtYeniKullaniciAdi.Clear();
            }
            else
            {
                MessageBox.Show("Bu kullanıcı adı başkası tarafından kullanılıyor. Lütfen başka bir isim seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvRezervasyonlar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRezervasyonlar.ClearSelection();
        }

        private void dgvCustomer_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvCustomer.ClearSelection();
        }

        private void txtOdaAra_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = dgvRooms.DataSource as DataTable;

            if (dt != null)
            {
                string aranan = txtOdaAra.Text;

                try
                {
                    dt.DefaultView.RowFilter = string.Format("Convert([Oda No], 'System.String') LIKE '%{0}%' OR Durum LIKE '%{0}%'", aranan);
                }
                catch (Exception)
                {
                    try
                    {
                        dt.DefaultView.RowFilter = string.Format("Convert(RoomNumber, 'System.String') LIKE '%{0}%' OR Status LIKE '%{0}%'", aranan);
                    }
                    catch (Exception ex)
                    {
                        string sutunAdlari = "";
                        foreach (DataColumn col in dt.Columns) sutunAdlari += col.ColumnName + " | ";
                        MessageBox.Show("Hata! Senin tablodaki sütunların gerçek adları şunlar:\n\n" + sutunAdlari);
                    }
                }
            }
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
    }
}
