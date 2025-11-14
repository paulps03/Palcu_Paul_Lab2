using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Palcu_Paul_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Adress { get; set; } // PDF-ul a scris 'Adress'
        public string Email { get; set; } // PDF-ul nu l-a făcut nullable
        public string? Phone { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName
        {
            get
            {
                return FirstName + " " + LastName; // Am corectat sintaxa
            }
        }

        public ICollection<Borrowing>? Borrowings { get; set; } // Am mutat în interiorul clasei
    }
}