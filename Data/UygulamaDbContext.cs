using Microsoft.EntityFrameworkCore;
using StokTakipMVC.Models;

namespace StokTakipMVC.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        public DbSet<Urun> Urunler { get; set; }
    }
}
/*Bu bir Gümrük Kapısıdır. Veriler uygulamadan veritabanına geçerken veya
 oradan gelirken mutlaka buradan geçer ve kontrol edilir.*/
 