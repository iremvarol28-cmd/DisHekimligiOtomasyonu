using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Response;
using Newtonsoft.Json;
using DisHekimligiOtomasyonu.Helpers;
using DisHekimligiOtomasyonu.Models;

namespace DisHekimligiOtomasyonu
{
    public partial class AdminDoctorForm: Form
    {
        FirebaseHelper dbHelper = new FirebaseHelper();
        public AdminDoctorForm()
        {
            InitializeComponent();
        }

        private void AdminDoctorForm_Load(object sender, EventArgs e)
        {
            DoctorListesiniGetir();
        }
        // --- 1. LİSTELEME (READ) ---
        private async void DoctorListesiniGetir()
        {
            try
            {
                FirebaseResponse response = await dbHelper.client.GetAsync("doctors");
                if (response.Body != "null")
                {
                    // Gelen veriyi Dictionary olarak alıyoruz
                    var dict = JsonConvert.DeserializeObject<Dictionary<string, Doctor>>(response.Body);

                    // Datagridview'e bağlamak için Listeye çeviriyoruz
                    var list = dict.Values.ToList();

                    dgvDoctors.DataSource = null; // Önce temizle
                    dgvDoctors.DataSource = list;
                }

                else
                {
                    dgvDoctors.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text)) return;

            // Yeni bir doktor nesnesi oluşturuyoruz (Person'dan miras aldı!)
            Doctor newDoctor = new Doctor
            {
                Id = Guid.NewGuid().ToString(), // Benzersiz ID
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                Specialization = txtSpecialization.Text
            };
            var response = await dbHelper.client.SetAsync("doctors/" + newDoctor.Id, newDoctor);

            MessageBox.Show("Doktor başarıyla eklendi.");
            Temizle();
            DoctorListesiniGetir();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null) return;

            string id = dgvDoctors.CurrentRow.Cells["Id"].Value.ToString();

            Doctor updatedDoctor = new Doctor
            {
                Id = id,
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                Specialization = txtSpecialization.Text
            };
            var response = await dbHelper.client.UpdateAsync("doctors/" + id, updatedDoctor);

            MessageBox.Show("Doktor güncellendi.");
            Temizle();
            DoctorListesiniGetir();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null) return;

            string id = dgvDoctors.CurrentRow.Cells["Id"].Value.ToString();

            // Kullanıcıdan onay alalım
            DialogResult result = MessageBox.Show("Bu doktoru silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                var response = await dbHelper.client.DeleteAsync("doctors/" + id);
                MessageBox.Show("Doktor silindi.");
                Temizle();
                DoctorListesiniGetir();
            }
        }

        private void dgvDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDoctors.CurrentRow != null)
            {
                txtFullName.Text = dgvDoctors.CurrentRow.Cells["FullName"].Value.ToString();
                txtPhone.Text = dgvDoctors.CurrentRow.Cells["Phone"].Value.ToString();
                txtSpecialization.Text = dgvDoctors.CurrentRow.Cells["Specialization"].Value.ToString();
            }
        }
            private void Temizle()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtSpecialization.Clear();
        }
    }
    }
    
