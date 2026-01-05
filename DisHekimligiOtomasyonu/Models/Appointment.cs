using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisHekimligiOtomasyonu.Models
{
    public class Appointment
    {
        public string Id { get; set; }
        public string Date { get; set; } // Firebase için string tutmak bazen tarih dönüşümünden daha kolaydır, DateTime da olabilir.
        public string Time { get; set; } // Saat ayrı olsun, yönetmesi kolay olur.

        // İlişkisel veriler (Hangi doktor, hangi hasta?)
        public string DoctorId { get; set; }
        public string DoctorName { get; set; } // Listelerken tekrar sorgu atmamak için adı da kaydediyoruz.

        public string PatientId { get; set; }
        public string PatientName { get; set; }

        public string Description { get; set; } // Yapılacak işlem notu
    }
}
