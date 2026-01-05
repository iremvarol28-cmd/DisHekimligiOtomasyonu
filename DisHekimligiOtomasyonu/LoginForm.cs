using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DisHekimligiOtomasyonu.Helpers;
using DisHekimligiOtomasyonu.Models;
using FireSharp.Response;
using Newtonsoft.Json;

namespace DisHekimligiOtomasyonu
{
    public partial class LoginForm: Form
    {
        // Firebase bağlantı yardımcımızı çağırıyoruz
        FirebaseHelper dbHelper = new FirebaseHelper();
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Boş alan kontrolü
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.");
                return;
            }

            try
            {
                // 2. Firebase'den kullanıcıları çek
                // Not: Gerçek projelerde sadece o kullanıcıyı sorgulamak daha performanslıdır
                // ancak öğrenci projelerinde "users" düğümünü çekip filtrelemek daha az hata çıkartır.
                FirebaseResponse response = await dbHelper.client.GetAsync("users");

                if (response.Body == "null")
                {
                    MessageBox.Show("Sistemde kayıtlı kullanıcı bulunamadı!");
                    return;
                }

                // Gelen veriyi Sözlük (Dictionary) formatına çeviriyoruz
                // Key: Firebase ID, Value: AppUser Nesnesi
                var usersList = JsonConvert.DeserializeObject<Dictionary<string, AppUser>>(response.Body);

                bool isUserFound = false;

                // 3. Kullanıcıyı listede ara
                foreach (var item in usersList)
                {
                    var user = item.Value;

                    if (user.Username == txtUsername.Text && user.Password == txtPassword.Text)
                    {
                        isUserFound = true;
                        MessageBox.Show($"Hoşgeldiniz, {user.FullName} ({user.Role})");

                        // BURADA YÖNLENDİRME YAPACAĞIZ (Bir sonraki adımda Dashboard eklenince aktif edeceğiz)
                         DashboardForm dashboard = new DashboardForm(user);
                        dashboard.Show();
                         this.Hide();

                        break; // Döngüden çık
                    }
                }

                if (!isUserFound)
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }

        }
        private async void CreateAdminUser()
        {
            AppUser newAdmin = new AppUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = "Sistem Yöneticisi",
                Phone = "5550001122",
                Username = "admin",
                Password = "123",
                Role = UserRole.Admin
            };

            // "users" düğümünün altına rastgele ID ile değil, kendi oluşturduğumuz ID ile ekleyelim
            var setter = await dbHelper.client.SetAsync("users/" + newAdmin.Id, newAdmin);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateAdminUser();

        }
    }
}
