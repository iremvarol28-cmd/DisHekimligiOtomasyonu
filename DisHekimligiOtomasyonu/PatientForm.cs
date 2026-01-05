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
    public partial class PatientForm : Form
    {
        FirebaseHelper dbHelper = new FirebaseHelper();
        public PatientForm()
        {
            InitializeComponent();
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            HastaListesiniGetir();
        }
        private async void HastaListesiniGetir()
        {
            try
            {
                FirebaseResponse response = await dbHelper.client.GetAsync("patients");
                if (response.Body != "null")
                {
                    var dict = JsonConvert.DeserializeObject<Dictionary<string, Patient>>(response.Body);
                    var list = dict.Values.ToList();

                    dgvPatients.DataSource = null;
                    dgvPatients.DataSource = list;

                    // İstersen ID sütununu gizleyebilirsin
                    // dgvPatients.Columns["Id"].Visible = false;
                }
                else
                {
                    dgvPatients.DataSource = null;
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

            Patient newPatient = new Patient
            {
                Id = System.Guid.NewGuid().ToString(), // Hata vermemesi için System.Guid kullandık
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                IdentityNumber = txtIdentityNumber.Text
            };
            var response = await dbHelper.client.SetAsync("patients/" + newPatient.Id, newPatient);

            MessageBox.Show("Hasta başarıyla eklendi.");
            Temizle();
            HastaListesiniGetir();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;

            string id = dgvPatients.CurrentRow.Cells["Id"].Value.ToString();

            Patient updatedPatient = new Patient
            {
                Id = id,
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                IdentityNumber = txtIdentityNumber.Text
            };
            await dbHelper.client.UpdateAsync("patients/" + id, updatedPatient);

            MessageBox.Show("Hasta güncellendi.");
            Temizle();
            HastaListesiniGetir();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;

            string id = dgvPatients.CurrentRow.Cells["Id"].Value.ToString();

            DialogResult result = MessageBox.Show("Bu hastayı silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                await dbHelper.client.DeleteAsync("patients/" + id);
                MessageBox.Show("Hasta silindi.");
                Temizle();
                HastaListesiniGetir();
            }
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPatients.CurrentRow != null)
            {
                txtFullName.Text = dgvPatients.CurrentRow.Cells["FullName"].Value.ToString();
                txtPhone.Text = dgvPatients.CurrentRow.Cells["Phone"].Value.ToString();
                txtIdentityNumber.Text = dgvPatients.CurrentRow.Cells["IdentityNumber"].Value.ToString();
            }
        }
        private void Temizle()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtIdentityNumber.Clear();
        }
    }
}
