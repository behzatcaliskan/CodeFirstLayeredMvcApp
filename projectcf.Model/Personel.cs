using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projectcf.Model
{
    public class Personel
    {
        [Key]
        public int PersonelNo { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Ad Soyad")]
        public string AdSoyad { get; set; } = null!;

        [Required]
        [Range(20, 45, ErrorMessage = "Bu Pozisyon sizin için uygun değil ")]
        [DisplayName("Yaş")]
        public int Yas { get; set; }

        [Required]
        [StringLength(30)]
        public string Meslek { get; set; } = null!;

        public int DepartmanNo { get; set; }

        [ForeignKey("DepartmanNo")]
        public Departman Departman { get; set; } = null!;
    }

}
