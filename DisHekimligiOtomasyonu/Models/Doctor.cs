using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisHekimligiOtomasyonu.Models
{
    public class Doctor : Person
    {
        public string Specialization { get; set; } // Uzmanlık Alanı
        // Doktorun randevularını basitçe yönetmek gerekirse buraya eklenebilir
        // Ancak Firebase NoSQL yapısında genelde Appointment tablosundan sorgularız.
    }
}
