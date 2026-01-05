using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisHekimligiOtomasyonu.Models
{
    // Inheritance: Kalıtım örneği (Person'dan türüyor)
    public class AppUser : Person
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; } // Enum yapısı
    }
}
