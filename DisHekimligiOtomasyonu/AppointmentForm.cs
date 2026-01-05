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
    public partial class AppointmentForm: Form
    {
        FirebaseHelper dbHelper = new FirebaseHelper();
        public AppointmentForm()
        {
            InitializeComponent();
        }

        private async void AppointmentForm_Load(object sender, EventArgs e)
        {
            await DoktorlariDoldur();
            await HastalariDoldur();
            RandevulariListele();

        }
        private async System.Threading.Tasks.Task DoktorlariDoldur()
        {
            var response = await dbHelper.client.GetAsync("doctors");
            if (response.Body != "null")
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, Doctor>>(response.Body);
                var list = dict.Values.ToList();

                // ComboBox Ayarları
                cmbDoctors.DataSource = list;
                cmbDoctors.DisplayMember = "FullName"; // Görünen yazı
                cmbDoctors.ValueMember = "Id";         // Arka plandaki değeri (ID)
            }
        }
        private async System.Threading.Tasks.Task HastalariDoldur()
        {
            var response = await dbHelper.client.GetAsync("patients");
            if (response.Body != "null")
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, Patient>>(response.Body);
                var list = dict.Values.ToList();

                cmbPatients.DataSource = list;
                cmbPatients.DisplayMember = "FullName";
                cmbPatients.ValueMember = "Id";
            }
        }
        private async void RandevulariListele()
        {
            try
            {
                var response = await dbHelper.client.GetAsync("appointments");
                if (response.Body != "null")
                {
                    var dict = JsonConvert.DeserializeObject<Dictionary<string, Appointment>>(response.Body);
                    var list = dict.Values.ToList();

                    dgvAppointments.DataSource = null;
                    dgvAppointments.DataSource = list;

                    // ID sütunlarını gizleyip sadece isimleri ve tarihi gösterebilirsin
                    dgvAppointments.Columns["Id"].Visible = false;
                    dgvAppointments.Columns["DoctorId"].Visible = false;
                    dgvAppointments.Columns["PatientId"].Visible = false;
                }
                else
                {
                    dgvAppointments.DataSource = null;
                }
            }
            catch
            {
                // Veri yoksa hata verme, boş geç
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbDoctors.SelectedIndex == -1 || cmbPatients.SelectedIndex == -1 || string.IsNullOrEmpty(txtTime.Text))
            {
                MessageBox.Show("Lütfen tüm alanları seçiniz.");
                return;
            }

            Appointment newAppt = new Appointment
            {
                Id = System.Guid.NewGuid().ToString(),
                Date = dtpDate.Value.ToShortDateString(), // Sadece tarihi al
                Time = txtTime.Text,

                // Seçilen Doktorun ID'si ve Adı
                DoctorId = cmbDoctors.SelectedValue.ToString(),
                DoctorName = cmbDoctors.Text,

                // Seçilen Hastanın ID'si ve Adı
                PatientId = cmbPatients.SelectedValue.ToString(),
                PatientName = cmbPatients.Text,

                Description = "Standart Randevu"
            };

            await dbHelper.client.SetAsync("appointments/" + newAppt.Id, newAppt);

            MessageBox.Show("Randevu oluşturuldu!");
            RandevulariListele();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;

            string id = dgvAppointments.CurrentRow.Cells["Id"].Value.ToString();

            if (MessageBox.Show("Randevuyu iptal etmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await dbHelper.client.DeleteAsync("appointments/" + id);
                MessageBox.Show("Randevu iptal edildi.");
                RandevulariListele();

            }
        }
    }
}
