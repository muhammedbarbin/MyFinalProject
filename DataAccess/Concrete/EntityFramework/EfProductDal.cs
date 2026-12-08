using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

//Entity Framework microsoftun ürünü ve bir ORM dir
//Object Relational Mapping. Veritabanı tablolarını
//nesne olarak kullanmamızı sağlar.//LINQ destekli çalışır
//amaç şu veritabanındaki tabloyu sanki class mış gibi
//onunla ilişkilendirilip bundan böyle bütün oprasyonları
//bizim LINQ ile yaptığımız bir ortam ORM veritabanı
//nesneleri ile kodlar arasında bir ilişki kurar 
//veritabanı işlerini yapar 
//NuGet paket yöneticisi 

//SOLİD 
//O Open Closed Principle: Yaptığın Yazılıma yeni bir özellik ekliyorsan mevcuttaki hiçbir koduna dokunamazsın  geliştirme prensiplerinden birisidir.
namespace DataAccess.Concrete.EntityFramework
{
    public class EfProductDal : IProductDal
    {
        public void Add(Product entity)
        {
            //IDisposable pattern implementation of C#
            using (NorthwindContext context= new NorthwindContext())
            {
                var addedEntity = context.Entry(entity);//referansı yakala
                addedEntity.State = EntityState.Added;//onun aslında eklenecek bir nesne olduğunu belirt
                context.SaveChanges();//ve son olarak ekle yani kaydet ..
            }
        }

        public void Delete(Product entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var deletedEntity = context.Entry(entity);
                deletedEntity.State = EntityState.Deleted;
                context.SaveChanges();
            }
        }

        public Product Get(Expression<Func<Product, bool>> filter)
        {
            using(NorthwindContext context = new NorthwindContext())
            {
                return context.Set<Product>().SingleOrDefault(filter); // producta git ve bana tek bir değer döndür
            }
        }

        public List<Product> GetAll(Expression<Func<Product, bool>> filter = null)
        {
            using(NorthwindContext context= new NorthwindContext())
            {
                //filter null ise ilk kısım çalışır değilse iknci kısım çalışır 
                return filter == null ? context.Set<Product>().ToList() :
                    context.Set<Product>().Where(filter).ToList(); // producta
                    //yerleş onu listeye çevir ve bana ver yani arka planda select * from product döner 
            }
        }

        public void Update(Product entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var updatedEntity = context.Entry(entity);
                updatedEntity.State = EntityState.Modified;
                context.SaveChanges();
            }
        }
    }
}
