using System;
using System.Windows.Forms;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace DisHekimligiOtomasyonu.Helpers
{
    public class FirebaseHelper
    {
        // 1. Firebase Konfigürasyonu
        public IFirebaseConfig config = new FirebaseConfig
        {
            // BURALARI KENDİ BİLGİLERİNLE DOLDUR:
            AuthSecret = "GVIUMyGkELTUzYTMlE8v3gdF10W6kRAlUAxFJKtl",
            BasePath = "https://dishekimligiotomasyonu-cbe2e-default-rtdb.europe-west1.firebasedatabase.app/"
        };

        public IFirebaseClient client;

        // 2. Bağlantıyı Oluşturan Metot
        public FirebaseHelper()
        {
            try
            {
                client = new FireSharp.FirebaseClient(config);
            }
            catch (Exception ex)
            {
                // Hata Yönetimi: Bağlantı başarısız olursa kullanıcıya bildir [cite: 11]
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + ex.Message);
            }
        }

        // Bağlantının başarılı olup olmadığını test eden bir metot
        public bool CheckConnection()
        {
            if (client != null)
                return true;
            else
                return false;
        }
    }
}