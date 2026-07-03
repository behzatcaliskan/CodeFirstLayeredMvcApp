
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
    public class Departman
    {

        [Key]
        public int DepartmanNo { get; set; }
        public string DepartmanAdi { get; set; }
        public int CalisanSayisi { get; set; }
        public string Aciklama { get; set; }
    }
}