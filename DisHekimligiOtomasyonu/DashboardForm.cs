using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DisHekimligiOtomasyonu.Models;

namespace DisHekimligiOtomasyonu
{
    public partial class DashboardForm: Form
    {
        // Giriş yapan kullanıcıyı burada tutacağız
        private AppUser currentUser;

        // Constructor'ı değiştirdik: Artık parametre olarak kullanıcı alıyor
        public DashboardForm(AppUser user)
        {
            InitializeComponent();
            this.currentUser = user; // Dışarıdan gelen kullanıcıyı içeri aldık
        }
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AppointmentForm apptForm = new AppointmentForm();
            apptForm.ShowDialog();
            MessageBox.Show("Randevu formu açılıyor...");
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // 1. Kullanıcıya hoşgeldin de
            lblWelcome.Text = $"Hoşgeldiniz, Sayın {currentUser.FullName}";

            // 2. YETKİLENDİRME KONTROLÜ (Role Based Access Control)
            // Eğer kullanıcı Admin değilse, Doktor Yönetimi butonunu gizle
            if (currentUser.Role != UserRole.Admin)
            {
                btnDoctors.Visible = false; // Veya Enabled = false yapabilirsin
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            AdminDoctorForm doctorForm = new AdminDoctorForm();
            doctorForm.ShowDialog();
            MessageBox.Show("Doktor formu açılıyor...");
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            PatientForm pForm = new PatientForm();
            pForm.ShowDialog();
            MessageBox.Show("Hasta formu açılıyor...");
        }
        private void btnAppointments_Click(object sender, EventArgs e)
        {
            
        }
    }
}
