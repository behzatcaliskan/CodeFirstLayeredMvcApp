namespace projectcf.Model.viewModel
{
 
    public class personellistview
    {
        public int PersonelNo { get; set; }
        public string AdSoyad { get; set; }
        public int Yas { get; set; }
        public string Meslek { get; set; }
        public string DepartmanAdi { get; set; }
        public string Aciklama { get; set; }
    }

   
    public class DepartmanPersonelSayisiViewModel
    {
        public int DepartmanNo { get; set; }
        public string DepartmanAdi { get; set; }
        public int CalisanSayisi { get; set; }
        public int KayitliPersonelSayisi { get; set; }
    }

  
    public class MeslekRaporViewModel
    {
        public string Meslek { get; set; }
        public int PersonelSayisi { get; set; }
    }

 
    public class NormalPersonelViewModel
    {
        public int PersonelNo { get; set; }
        public string AdSoyad { get; set; }
        public int Yas { get; set; }
        public string Meslek { get; set; }
    }

  
    public class OtuzYasUstuPersonelViewModel
    {
        public string AdSoyad { get; set; }
        public int Yas { get; set; }
        public string Meslek { get; set; }
        public string DepartmanAdi { get; set; }
    }
}