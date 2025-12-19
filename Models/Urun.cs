using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // <-- Bunu eklemeyi unutma!
namespace StokTakipMVC.Models
{
    public class Urun
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string Ad { get; set; }
        public decimal Fiyat { get; set; }
        public int StokAdedi { get; set; }
    }
}

/*Biz C# dilinde "Bu bir sınıftır (class)" dedik ama Entity Framework bunu şöyle anladı: 
"Ha, demek ki veritabanında Urunler diye bir tablo olacak.
 Bu tablonun da Ad, Fiyat, Stok diye sütunları olacak." */