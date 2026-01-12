using Hotel_Management_System.Database;
using Hotel_Management_System.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtUsername;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string role;
            string kadi = txtUsername.Text.Trim();
            string sifre = txtPassword.Text;

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                return;
            }

            LoginStatus sonuc = DatabaseHelper.ValidateUser(kadi, sifre, out role);

            switch (sonuc)
            {
                case LoginStatus.Basarili:
                    // --- GÜNCELLEME BURADA ---

                    // 1. Eğer ADMİN ise Yönetici Paneline git
                    if (role == "Admin")
                    {
                        AdminMainPage admin = new AdminMainPage(role,kadi);
                        admin.Show();
                    }
                    // 2. Eğer RESEPSİYONİST ise Operasyon Paneline git
                    else if (role == "Receptionist")
                    {
                        // UserMainPage artık hem rolü hem de kullanıcı adını alıyor
                        UserMainPage main = new UserMainPage(role, kadi);
                        main.Show();
                    }
                    // 3. Bilinmeyen bir rol gelirse (Güvenlik önlemi)
                    else
                    {
                        MessageBox.Show("Yetkisiz giriş veya tanımsız rol!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    this.Hide(); // Giriş ekranını gizle
                    break;

                case LoginStatus.KullaniciYok:
                    MessageBox.Show("Kullanıcı bulunamadı");
                    break;

                case LoginStatus.SifreHatali:
                    MessageBox.Show("Şifre yanlış");
                    txtPassword.Clear();
                    break;

                case LoginStatus.VeritabaniHatasi:
                    MessageBox.Show("Veritabanı hatası");
                    break;
            }
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
