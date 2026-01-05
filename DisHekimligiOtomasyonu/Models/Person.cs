using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisHekimligiOtomasyonu.Models
{
    // Abstract Class: Soyutlama örneği.
    public abstract class Person
    {
        public string Id { get; set; } // Firebase'deki Unique Key
        public string FullName { get; set; }
        public string Phone { get; set; }
    }
}