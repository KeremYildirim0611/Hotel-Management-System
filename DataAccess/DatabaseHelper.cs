using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography; 
using System.Security.Cryptography;
using System.Text;                  
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System.Database
{
    

    public enum LoginStatus
    {
        Basarili,
        KullaniciYok,
        SifreHatali,
        VeritabaniHatasi
    }

    internal static class DatabaseHelper
    {
        private static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
        // 🔹 Database yolu (exe ile aynı klasörde olur)
        private static readonly string dbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");

        private static readonly string connectionString =
            $"Data Source={dbPath};Version=3;";

        // 🔴 PROGRAM AÇILIRKEN ÇAĞRILACAK
        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string usersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT UNIQUE NOT NULL,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL
                );";

                using (var cmd = new SQLiteCommand(usersTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            SeedAdmin(); // 🔴 İlk admin
        }

        // 🔹 İlk Admin Kullanıcı
        private static void SeedAdmin()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string checkSql = "SELECT COUNT(*) FROM Users WHERE Username='admin'";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count == 0)
                    {
                        string insertSql = @"
                        INSERT INTO Users (Username, PasswordHash, Role)
                        VALUES (@u, @p, @r)";

                        using (var cmd = new SQLiteCommand(insertSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@u", "admin");
                            cmd.Parameters.AddWithValue("@p", HashPassword("admin123"));
                            cmd.Parameters.AddWithValue("@r", "Admin");
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // 2. VERSİYON: Admin İçin (Yetki Seçmeli)
        // Admin panelinde bu çağrılacak.
        public static bool RegisterUser(string username, string password, string role)
        {
            try
            {
                using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username=@u";
                    using (var checkCmd = new SQLiteCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@u", username);
                        if (Convert.ToInt64(checkCmd.ExecuteScalar()) > 0)
                            return false; // Zaten var
                    }

                    string hash = HashPassword(password);

                    // C) KAYIT (Gelen 'role' değişkenini kullanıyoruz)
                    string insertSql = @"INSERT INTO Users (Username, PasswordHash, Role) VALUES (@u, @p, @r)";

                    using (var cmd = new SQLiteCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", hash);
                        cmd.Parameters.AddWithValue("@r", role); // <-- Dinamik Yetki
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // 🔹 Login Kontrolü
        public static LoginStatus ValidateUser(string username, string password, out string role)
        {
            role = "";

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                    SELECT PasswordHash, Role 
                    FROM Users WHERE Username=@u";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        var reader = cmd.ExecuteReader();

                        if (!reader.Read())
                            return LoginStatus.KullaniciYok;

                        string dbHash = reader["PasswordHash"].ToString();
                        role = reader["Role"].ToString();

                        if (dbHash == HashPassword(password))
                            return LoginStatus.Basarili;
                        else
                            return LoginStatus.SifreHatali;
                    }
                }
            }
            catch
            {
                return LoginStatus.VeritabaniHatasi;
            }
        }

        // 🔐 HASH
        private static string HashPassword(string raw)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static DataTable GetRooms()
        {
            DataTable dt = new DataTable();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string dbName = "hotel.db"; 
                string tamYol = System.IO.Path.GetFullPath(dbName);
                string sql = "SELECT RoomNumber AS 'Oda No', RoomType AS 'Oda Tipi', Status AS 'Durum', Price AS 'Fiyat' FROM Rooms ORDER BY CAST(RoomNumber AS INTEGER) ASC";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetAvailableRooms()
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();

                string sql = "SELECT * FROM Rooms WHERE Status = 'Boş'";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }


        public static bool MakeReservation(string name, string phone, int secilenOdaNo, DateTime checkIn, DateTime checkOut)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction()) // İşlemleri garantiye alalım
                {
                    try
                    {
                        string insertSql = @"INSERT INTO Reservations 
                                     (CustomerName, Phone, RoomNumber, CheckIn, CheckOut) 
                                     VALUES (@name, @phone, @rNo, @in, @out)";

                        using (var cmdInsert = new SQLiteCommand(insertSql, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@name", name);
                            cmdInsert.Parameters.AddWithValue("@phone", phone);
                            cmdInsert.Parameters.AddWithValue("@rNo", secilenOdaNo);
                            cmdInsert.Parameters.AddWithValue("@in", checkIn.ToString("yyyy-MM-dd"));
                            cmdInsert.Parameters.AddWithValue("@out", checkOut.ToString("yyyy-MM-dd"));
                            cmdInsert.ExecuteNonQuery();
                        }

                        string updateSql = "UPDATE Rooms SET Status = 'Dolu' WHERE RoomNumber = @rNo";

                        using (var cmdUpdate = new SQLiteCommand(updateSql, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@rNo", secilenOdaNo);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); 
                        System.Windows.Forms.MessageBox.Show("Hata: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        public static DataTable GetReservations()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT 
                        Id, 
                        CustomerName, 
                        Phone, 
                        RoomNumber, 
                        CAST(CheckIn AS TEXT) as CheckIn, 
                        CAST(CheckOut AS TEXT) as CheckOut, 
                        Durum 
                       FROM Reservations";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable GetUniqueCustomers()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT 
                        CustomerName, 
                        Phone, 
                        COUNT(*) as ZiyaretSayisi,
                        CAST(MAX(CheckIn) AS TEXT) as SonGiris
                       FROM Reservations 
                       GROUP BY CustomerName, Phone
                       ORDER BY CustomerName ASC";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt); 
                    return dt;
                }
            }
        }
        public static DataTable GetUniqueCustomer()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT 
                        CustomerName, 
                        Phone, 
                        COUNT(*) as ZiyaretSayisi,
                        CAST(MAX(CheckIn) AS TEXT) as SonGiris,
                        CAST(MAX(CheckOut) AS TEXT) as SonCikis
                       FROM Reservations 
                       GROUP BY CustomerName, Phone
                       ORDER BY CustomerName ASC";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Check-In İşlemi 
        public static bool CheckIn(int rezId, int odaNo)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1️⃣ Rezervasyon durumunu güncelle
                        SQLiteCommand cmdRez = new SQLiteCommand(
                            "UPDATE Reservations SET Durum = 'Check-In' WHERE Id = @id",
                            conn, tran);
                        cmdRez.Parameters.AddWithValue("@id", rezId);
                        cmdRez.ExecuteNonQuery();

                        // 2️⃣ Oda durumunu güncelle
                        SQLiteCommand cmdRoom = new SQLiteCommand(
                            "UPDATE Rooms SET Status = 'Dolu' WHERE RoomNumber = @oda",
                            conn, tran);
                        cmdRoom.Parameters.AddWithValue("@oda", odaNo);
                        cmdRoom.ExecuteNonQuery();

                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Check-In Hatası:\n" + ex.Message);
                        return false;
                    }
                }
            }
        }

        // DatabaseHelper.cs içine eklenecek Check-Out Metodu
        public static bool CheckOut(int roomNumber, out string message)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                try
                {
                    // 1. Odayı 'Boş' durumuna getir (UPDATE işlemi burada yapılıyor)
                    string sql = "UPDATE Rooms SET Status = 'Boş' WHERE RoomNumber = @rNo";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@rNo", roomNumber);
                        int etkilenenSatir = cmd.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            // İstersen burada Reservations tablosundan da kaydı silebilirsin.
                            // Şimdilik sadece odayı boşaltıyoruz.
                            message = roomNumber + " nolu odadan çıkış yapıldı. Oda artık müsait.";
                            return true;
                        }
                        else
                        {
                            message = "Oda bulunamadı veya zaten boş.";
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    message = "Veritabanı hatası: " + ex.Message;
                    return false;
                }
            }
        }

        public static bool UpdateReservationStatus(int rezId, int roomNo, string newStatus)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1️⃣ Rezervasyon durumunu güncelle
                        var cmd1 = new SQLiteCommand(
                            "UPDATE Reservations SET Durum = @d WHERE Id = @id",
                            conn, tran);

                        cmd1.Parameters.AddWithValue("@d", newStatus);
                        cmd1.Parameters.AddWithValue("@id", rezId);
                        cmd1.ExecuteNonQuery();

                        // 2️⃣ Oda durumunu belirle
                        string odaDurumu;

                        if (newStatus == "Check-In")
                            odaDurumu = "Dolu";
                        else if (newStatus == "Check-Out")
                            odaDurumu = "Boş";
                        else
                            throw new Exception("Geçersiz rezervasyon durumu!");

                        // 3️⃣ Oda durumunu güncelle
                        var cmd2 = new SQLiteCommand(
                            "UPDATE Rooms SET Status = @od WHERE RoomNumber = @o",
                            conn, tran);

                        cmd2.Parameters.AddWithValue("@od", odaDurumu);
                        cmd2.Parameters.AddWithValue("@o", roomNo);
                        cmd2.ExecuteNonQuery();

                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("UpdateReservationStatus Hatası:\n" + ex.Message);
                        return false;
                    }
                }
            }
        }




        public static bool DeleteReservation(int id, int roomNumber)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlSil = "DELETE FROM Reservations WHERE Id = @id";

                        using (var cmdSil = new SQLiteCommand(sqlSil, conn))
                        {
                            cmdSil.Parameters.AddWithValue("@id", id);
                            cmdSil.ExecuteNonQuery();
                        }

                        string sqlOda = "UPDATE Rooms SET Status = 'Boş' WHERE RoomNumber = @rNo";
                        using (var cmdOda = new SQLiteCommand(sqlOda, conn))
                        {
                            cmdOda.Parameters.AddWithValue("@rNo", roomNumber);
                            cmdOda.ExecuteNonQuery();
                        }

                        transaction.Commit(); // İşlemi onayla
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback(); // Hata varsa geri al
                        return false;
                    }
                }
            }
        }

        public static bool UpdateCustomerInfo(string oldName, string oldPhone, string newName, string newPhone)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                string sql = @"UPDATE Reservations 
                       SET CustomerName = @newName, Phone = @newPhone 
                       WHERE CustomerName = @oldName AND Phone = @oldPhone";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@newName", newName);
                    cmd.Parameters.AddWithValue("@newPhone", newPhone);
                    cmd.Parameters.AddWithValue("@oldName", oldName);
                    cmd.Parameters.AddWithValue("@oldPhone", oldPhone);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteCustomerAndHistory(string ad, string tel)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction()) // İşlemleri garantiye alıyoruz
                {
                    try
                    {
                        // 1. ADIM: Bu müşteri şu an hangi odada kalıyor? (Aktif rezervasyonları bul)
                        string bulSql = @"SELECT RoomNumber FROM Reservations 
                                  WHERE CustomerName = @ad AND Phone = @tel 
                                  AND Durum IN ('Giris', 'Check-In', 'Dolu')";

                        List<string> bosaltilacakOdalar = new List<string>();

                        using (var cmdBul = new SQLiteCommand(bulSql, conn))
                        {
                            cmdBul.Parameters.AddWithValue("@ad", ad);
                            cmdBul.Parameters.AddWithValue("@tel", tel);
                            using (var dr = cmdBul.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    bosaltilacakOdalar.Add(dr["RoomNumber"].ToString());
                                }
                            }
                        }

                        // 2. ADIM: Bulunan odaların durumunu 'Boş' yap
                        foreach (string odaNo in bosaltilacakOdalar)
                        {
                            string updateSql = "UPDATE Rooms SET Status = 'Boş' WHERE RoomNumber = @odaNo";
                            using (var cmdUpdate = new SQLiteCommand(updateSql, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@odaNo", odaNo);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }

                        // 3. ADIM: Müşteriyi ve kayıtlarını sil
                        string deleteSql = "DELETE FROM Reservations WHERE CustomerName = @ad AND Phone = @tel";
                        using (var cmdDelete = new SQLiteCommand(deleteSql, conn))
                        {
                            cmdDelete.Parameters.AddWithValue("@ad", ad);
                            cmdDelete.Parameters.AddWithValue("@tel", tel);
                            cmdDelete.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Hepsini onayla
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback(); // Hata olursa işlemleri geri al
                        return false;
                    }
                }
            }
        }

        public static DataTable GetOccupiedRooms()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT 
                        rm.RoomNumber, 
                        rm.Price,
                        -- Eğer müşteri adı yoksa (Manuel doluysa) 'Gişe/Manuel' yazsın
                        IFNULL(r.CustomerName, 'Yönetici/Manuel') as CustomerName, 
                        CAST(r.CheckIn AS TEXT) as CheckIn, 
                        CAST(r.CheckOut AS TEXT) as CheckOut
                       FROM Rooms rm
                       LEFT JOIN Reservations r 
                            ON rm.RoomNumber = r.RoomNumber 
                            AND r.Durum NOT IN ('Check-Out', 'Cikis', 'Boş')
                       WHERE rm.Status = 'Dolu'
                       GROUP BY rm.RoomNumber";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Ödemeyi Veritabanına Kaydet
        public static bool AddPayment(int roomNo, string customer, decimal amount, string method)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Payments (RoomNumber, CustomerName, PaymentDate, TotalAmount, PaymentMethod) VALUES (@r, @c, @d, @a, @m)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@r", roomNo);
                    cmd.Parameters.AddWithValue("@c", customer);
                    cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    cmd.Parameters.AddWithValue("@a", amount);
                    cmd.Parameters.AddWithValue("@m", method);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static DateTime GetLastEntryDate(int roomNo, string customerName)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                string query = @"
            SELECT TOP 1 GirisTarihi 
            FROM Customers 
            WHERE RoomNumber = @RoomNo AND CustomerName = @Name 
            ORDER BY GirisTarihi DESC";

                SQLiteCommand cmd = new SQLiteCommand(query, con);
                cmd.Parameters.AddWithValue("@RoomNo", roomNo);
                cmd.Parameters.AddWithValue("@Name", customerName);

                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        return Convert.ToDateTime(result);
                    else
                        return DateTime.MinValue; // Kayıt bulunamazsa çok eski bir tarih dön
                }
                catch
                {
                    return DateTime.MinValue;
                }
            }
        }

        // Parametre olarak artık müşterinin giriş tarihini de alıyoruz
        public static bool IsPaymentExists(int roomNo, string customerName, DateTime girisTarihi)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                string query = @"
            SELECT COUNT(*) 
            FROM Payments 
            WHERE RoomNumber = @RoomNo 
            AND CustomerName = @Name
            AND PaymentDate >= @GirisTarihi";

                SQLiteCommand cmd = new SQLiteCommand(query, con);
                cmd.Parameters.AddWithValue("@RoomNo", roomNo);
                cmd.Parameters.AddWithValue("@Name", customerName);
                cmd.Parameters.AddWithValue("@GirisTarihi", girisTarihi);

                try
                {
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static bool IsPaymentExistsForActiveStay(int roomNo, string customerName)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();

                // 1. ADIM: Müşterinin odaya EN SON giriş tarihini bul
                // (ID'si en büyük olan kayıt, en son kayıttır)
                string entryQuery = @"
            SELECT  CheckIn 
            FROM Reservations 
            WHERE RoomNumber = @RoomNo AND CustomerName = @Name 
            ORDER BY Id DESC LIMIT 1"; // MusteriID yoksa 'GirisTarihi DESC' yap

                SQLiteCommand cmdEntry = new SQLiteCommand(entryQuery, con);
                cmdEntry.Parameters.AddWithValue("@RoomNo", roomNo);
                cmdEntry.Parameters.AddWithValue("@Name", customerName);

                object resultEntry = cmdEntry.ExecuteScalar();

                // Eğer müşterinin giriş kaydı hiç bulunamazsa, kontrol yapamayız, false dön.
                if (resultEntry == null) return false;

                DateTime girisTarihi = Convert.ToDateTime(resultEntry);

                // 2. ADIM: Bu giriş tarihinden İTİBAREN ödeme yapılmış mı?
                // ÖNEMLİ: Saati devreden çıkarmak için veritabanında da CAST AS DATE kullanıyoruz.
                // Böylece 12'sinde girip 12'sinde ödese bile yakalarız.
                string paymentQuery = @"
            SELECT COUNT(*) 
            FROM Payments 
            WHERE RoomNumber = @RoomNo 
            AND CustomerName = @Name
            AND PaymentDate >= @GirisTarihi";

                SQLiteCommand cmdPay = new SQLiteCommand(paymentQuery, con);
                cmdPay.Parameters.AddWithValue("@RoomNo", roomNo);
                cmdPay.Parameters.AddWithValue("@Name", customerName);
                // Tarihin saatini siliyoruz, sadece günü gönderiyoruz (Örn: 2025-12-12 00:00:00)
                cmdPay.Parameters.AddWithValue("@GirisTarihi", girisTarihi.Date);

                int count = Convert.ToInt32(cmdPay.ExecuteScalar());

                return count > 0; // 0'dan büyükse ödeme VAR demektir.
            }
        }

        public static int GetCurrentCustomerID(int roomNumber)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                // O odada şu an 'Aktif' (çıkış yapmamış) olan müşterinin ID'sini getir
                string query = "SELECT MusteriID FROM Customers WHERE RoomNumber = @RoomNo AND Durum = 'Aktif'";
                // Not: 'Durum' sütunun yoksa çıkış tarihi boş olanları çekebilirsin: "WHERE RoomNumber=@RoomNo AND CikisTarihi IS NULL"

                SQLiteCommand cmd = new SQLiteCommand(query, con);
                cmd.Parameters.AddWithValue("@RoomNo", roomNumber);

                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        return Convert.ToInt32(result);
                    else
                        return 0; // Müşteri bulunamadı
                }
                catch
                {
                    return 0;
                }
            }
        }

        // Kullanıcı şifresini değiştirmek için metot
        public static bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();

                // 1. Şifreleri Hash'le (Login sayfanla aynı algoritma olmalı, genelde MD5 veya SHA256)
                string hashedOldPassword = ComputeHash(oldPassword);
                string hashedNewPassword = ComputeHash(newPassword);

                // 2. KONTROL SORGUSU
                string sqlCheck = "SELECT COUNT(*) FROM Users WHERE Username=@user AND PasswordHash=@pass";

                using (var cmdCheck = new SQLiteCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@user", username);
                    cmdCheck.Parameters.AddWithValue("@pass", hashedOldPassword);

                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

                    // Eğer 0 ise, ya kullanıcı yok ya da eski şifre yanlıştır.
                    if (count == 0) return false;
                }

                // 3. GÜNCELLEME SORGUSU
                string sqlUpdate = "UPDATE Users SET PasswordHash=@newPass WHERE Username=@user";

                using (var cmdUpdate = new SQLiteCommand(sqlUpdate, conn))
                {
                    cmdUpdate.Parameters.AddWithValue("@newPass", hashedNewPassword);
                    cmdUpdate.Parameters.AddWithValue("@user", username);

                    return cmdUpdate.ExecuteNonQuery() > 0;
                }
            }
        }

        // Şifreyi karmaşık hale getiren (Hashleyen) metot
        public static string ComputeHash(string rawData)
        {
            // SHA256 kullanıyoruz!
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    // "x2" küçük harf hash üretir. Eğer veritabanında büyük harfliyse (örn: 5A3F...) burayı "X2" yap.
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool ChangeUsername(string oldName, string newName)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();

                // 1. KONTROL: Bu yeni ismi başkası kullanıyor mu?
                string sqlCheck = "SELECT COUNT(*) FROM Users WHERE Username = @new";
                using (var cmdCheck = new SQLiteCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@new", newName);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

                    if (count > 0) return false; // Bu isim zaten var!
                }

                // 2. GÜNCELLEME: Eski ismin yerine yenisini yaz
                string sqlUpdate = "UPDATE Users SET Username = @new WHERE Username = @old";
                using (var cmdUpdate = new SQLiteCommand(sqlUpdate, conn))
                {
                    cmdUpdate.Parameters.AddWithValue("@new", newName);
                    cmdUpdate.Parameters.AddWithValue("@old", oldName);

                    return cmdUpdate.ExecuteNonQuery() > 0;
                }
            }
        }

        // 1. TÜM KULLANICILARI LİSTELEME
        public static DataTable GetAllUsers()
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                // Şifreleri (Hash) güvenlik gereği listeye çekmeyelim, sadece ID, İsim ve Rol yeterli.
                string sql = "SELECT Id, Username, Role FROM Users";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    using (var da = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 2. KULLANICI SİLME
        public static bool DeleteUser(int id)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                string sql = "DELETE FROM Users WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 3. KULLANICI GÜNCELLEME (İsim, Yetki ve İsteğe Bağlı Şifre)
        public static bool UpdateUser(int id, string username, string role, string newPassword)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                string sql;

                // Eğer şifre kutusu boşsa, şifreye dokunma, sadece isim ve yetkiyi güncelle
                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    sql = "UPDATE Users SET Username=@user, Role=@role WHERE Id=@id";
                }
                else
                {
                    // Şifre kutusu doluysa, şifreyi de güncelle (Tabii ki HASHleyerek)
                    sql = "UPDATE Users SET Username=@user, Role=@role, PasswordHash=@pass WHERE Id=@id";
                }

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@id", id);

                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        // Şifreleme metodunu çağır (SHA256 veya MD5 hangisini kullanıyorsan)
                        cmd.Parameters.AddWithValue("@pass", ComputeHash(newPassword));
                    }

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // --- ODA YÖNETİMİ ---

        // 1. LİSTELEME
        public static DataTable GetAllRooms()
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                string sql = "SELECT * FROM Rooms ORDER BY CAST(RoomNumber AS INTEGER) ASC";
                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

   

        // ODA SİLME
        public static bool DeleteRoom(int id)
        {
            using (var conn = new SQLiteConnection("Data Source=hotel.db;Version=3;"))
            {
                conn.Open();
                string sql = "DELETE FROM Rooms WHERE Id=@id"; // Görseldeki sütun adı: Id
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public static bool AddRoom(int roomNo, string type, decimal price, string status)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Rooms (RoomNumber, RoomType, Price, Status) VALUES (@no, @type, @price, @status)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@no", roomNo);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@price", price); // Fiyat (Sayısal)
                    cmd.Parameters.AddWithValue("@status", status); // Boş, Dolu, Temizlik
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        // 4. Oda Güncelle (Fiyat veya Durum değişimi için)
        public static bool UpdateRoom(int id, int roomNo, string type, decimal price, string status)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Rooms 
                       SET RoomNumber = @no, RoomType = @type, Price = @price, Status = @status 
                       WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@no", roomNo);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@status", status);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // --- REZERVASYON BÖLÜMÜ KODLARI ---

        // 1. Sadece BOŞ olan odaları getir (ComboBox için)
        public static DataTable GetEmptyRooms()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT RoomNumber FROM Rooms WHERE Status = 'Boş'";
                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Seçilen odanın gecelik fiyatını getir (Hesaplama için)
        public static decimal GetRoomPrice(int roomNumber)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Price FROM Rooms WHERE RoomNumber = @no";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@no", roomNumber);
                    object result = cmd.ExecuteScalar();
                    // Eğer sonuç null değilse paraya çevir, yoksa 0 döndür
                    return result != null ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        // 3. Yeni Rezervasyon Ekle (Hem rezervasyon ekler hem odayı 'Dolu' yapar)
        public static bool AddReservation(string ad, string tel, int odaNo, DateTime giris, DateTime cikis, decimal toplamTutar)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction()) // İki işlem aynı anda olsun diye
                {
                    try
                    {
                        // A) Rezervasyonu Kaydet
                        string sqlRez = @"INSERT INTO Reservations 
                                (CustomerName, Phone, RoomNumber, CheckIn, CheckOut, Durum) 
                                VALUES (@ad, @tel, @oda, @giris, @cikis, 'Rezervasyon')";

                        using (var cmd = new SQLiteCommand(sqlRez, conn))
                        {
                            cmd.Parameters.AddWithValue("@ad", ad);
                            cmd.Parameters.AddWithValue("@tel", tel);
                            cmd.Parameters.AddWithValue("@oda", odaNo);
                            cmd.Parameters.AddWithValue("@giris", giris.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@cikis", cikis.ToString("yyyy-MM-dd"));
                            cmd.ExecuteNonQuery();
                        }

                        // B) Odanın Durumunu 'Dolu' Yap
                        string sqlOda = "UPDATE Rooms SET Status = 'Dolu' WHERE RoomNumber = @oda";
                        using (var cmd = new SQLiteCommand(sqlOda, conn))
                        {
                            cmd.Parameters.AddWithValue("@oda", odaNo);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Kaydet
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback(); // Hata varsa geri al
                        return false;
                    }
                }
            }
        }

        // 4. Rezervasyon İptal Et (Rezervasyonu siler, odayı 'Boş' yapar)
        public static bool CancelReservation(int rezId, int odaNo)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // A) Rezervasyonu Sil
                        string sqlSil = "DELETE FROM Reservations WHERE Id = @id";
                        using (var cmd = new SQLiteCommand(sqlSil, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", rezId);
                            cmd.ExecuteNonQuery();
                        }

                        // B) Odayı Tekrar 'Boş' Yap
                        string sqlOda = "UPDATE Rooms SET Status = 'Boş' WHERE RoomNumber = @no";
                        using (var cmd = new SQLiteCommand(sqlOda, conn))
                        {
                            cmd.Parameters.AddWithValue("@no", odaNo);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        // Seçilen müşterinin eski konaklamalarını getir
        public static DataTable GetCustomerHistory(string name, string phone)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // Tarih hatası almamak için yine CAST kullanıyoruz
                string sql = @"SELECT 
                        RoomNumber as 'Oda No', 
                        CAST(CheckIn AS TEXT) as 'Giriş Tarihi', 
                        CAST(CheckOut AS TEXT) as 'Çıkış Tarihi',
                        Durum
                       FROM Reservations 
                       WHERE CustomerName = @ad AND Phone = @tel
                       ORDER BY CheckIn DESC"; // En son gelişi en üstte olsun

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@ad", name);
                    da.SelectCommand.Parameters.AddWithValue("@tel", phone);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Tüm Tamamlanmış Ödemeleri Getir
        // Payments Tablosunu Getir (GERÇEK SÜTUN İSİMLERİYLE)
        public static DataTable GetPaymentRecords()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // RESİMDEKİ SÜTUNLARA GÖRE SORGUMUZ:
                string sql = @"SELECT 
                        Id,
                        RoomNumber as 'Oda No',
                        CustomerName as 'Müşteri',
                        TotalAmount as 'Tutar',
                        PaymentMethod as 'Ödeme Yöntemi',
                        CAST(PaymentDate AS TEXT) as 'Tarih'
                       FROM Payments 
                       ORDER BY PaymentDate DESC";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Tarih Aralığına Göre Ödemeleri Getir
        public static DataTable GetPaymentsByDate(DateTime baslangic, DateTime bitis)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // SQL Sorgusu: PaymentDate sütunu, verilen iki tarih arasında olanları getir.
                string sql = @"SELECT 
                        Id,
                        RoomNumber as 'Oda No',
                        CustomerName as 'Müşteri',
                        TotalAmount as 'Tutar',
                        PaymentMethod as 'Ödeme Yöntemi',
                        CAST(PaymentDate AS TEXT) as 'Tarih'
                       FROM Payments 
                       WHERE PaymentDate BETWEEN @tarih1 AND @tarih2
                       ORDER BY PaymentDate DESC";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    // SQLite tarih formatı hassastır. Formatı yyyy-MM-dd HH:mm:ss olarak yolluyoruz.
                    // Başlangıç günün başı (00:00:00), Bitiş günün sonu (23:59:59) olsun.
                    string t1 = baslangic.ToString("yyyy-MM-dd 00:00:00");
                    string t2 = bitis.ToString("yyyy-MM-dd 23:59:59");

                    da.SelectCommand.Parameters.AddWithValue("@tarih1", t1);
                    da.SelectCommand.Parameters.AddWithValue("@tarih2", t2);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 1. Grafik İçin: Oda Durumlarını Say (Dolu: 5, Boş: 3 vs.)
        public static DataTable GetRoomStatusData()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // Status sütununa göre grupla ve say
                string sql = "SELECT Status, COUNT(*) as Sayi FROM Rooms GROUP BY Status";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Grafik İçin: Ödeme Yöntemine Göre Toplam Para
        public static DataTable GetIncomeByMethod()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // Nakit ne kadar, Kredi Kartı ne kadar toplanmış?
                string sql = "SELECT PaymentMethod, SUM(TotalAmount) as Toplam FROM Payments GROUP BY PaymentMethod";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static bool IsRoomOccupied(int odaNo)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT Status FROM Rooms WHERE RoomNumber = @oda",
                    conn);

                cmd.Parameters.AddWithValue("@oda", odaNo);

                object result = cmd.ExecuteScalar();

                if (result == null)
                    return false;

                return result.ToString() == "Dolu";
            }
        }




        // Aylık Gelirleri Getiren Metot
        public static DataTable GetMonthlyIncome()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // SQL BÜYÜSÜ: strftime('%Y-%m', ...) tarihleri '2025-12' formatına çevirir ve buna göre toplar.
                string sql = @"SELECT 
                        strftime('%Y-%m', PaymentDate) as Ay, 
                        SUM(TotalAmount) as ToplamKazanc 
                       FROM Payments 
                       GROUP BY strftime('%Y-%m', PaymentDate) 
                       ORDER BY Ay ASC";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

    }
}
