using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    // Context: Db tabloları ile proje classlarını bağlamak 
    //C# ta \ ters slaşın başka anlamaları da vardır başına @ konulduğunda bu ters slaşı normal ters slaş olarak algıla anlamaına gelir 
    public class NorthwindContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Server=DESKTOP-U6QV78E\SQLEXPRESS;Database=Northwind;Trusted_Connection=true"
            //şimdi yukarıdaki cümle sırayla şu demek ilk verilen Server=DESKTOP-U6QV78E\SQLEXPRES bu sunucu adı 
            //senin lokalinde olduğu için bilgisayarında geçen adı verdin sql explorerdaki 
            //ikinci olarak Database=Northwind bu da ordaki sunucun içindeki databaselerden northwindi seçme anlamaına gelir 
            //son olarak Trusted_Connection=true" bu da kullanıcı adı ve şifre yani yetki istemesin diye yazılıyor buda 
            //gerçek sistemlerde güçlü bir domain yönetimi varsa yine bu şekilde kullanılır 
            // bu güvensiz olduğu anlamına gelmez doğrusuu bu gerçek sistemlerde kullanıcı adı ve şifre kullanılır 
            //sql serverda aşağıdakileri ister büyük ister küçük harfle yaz kabull eder ama postgre de aynı şey yok 
            //case sensitive olmadığı için kabul etmez 
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-U6QV78E\SQLEXPRESS;Database=Northwind;Trusted_Connection=true;TrustServerCertificate=True;");
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }

    }
}
