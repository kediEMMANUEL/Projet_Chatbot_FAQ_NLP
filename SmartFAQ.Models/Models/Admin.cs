using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartFAQ.Models.Models
{
    public class Admin
    {
        [Key]
        public int IdAdmin { get; set; }

        public string NomUtilisateur { get; set; } = string.Empty;

        public byte[] MotDePasseHash { get; set; } = Array.Empty<byte>();

        public byte[] Sel { get; set; } = Array.Empty<byte>();
    }
}
