using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.InMemory
{

    public class InMemoryProductDal : IProductDal
    {
        List<Product> _products;
        public InMemoryProductDal()
        {
            _products = new List<Product>
            {
                new Product{ProductId=1,CategoryId=2, ProductName="Bardak",UnitPrice=15,UnitsInStock=15},
                new Product{ProductId=2,CategoryId=2, ProductName="Kamera",UnitPrice=500,UnitsInStock=3},
                new Product{ProductId=3,CategoryId=2, ProductName="Telefon",UnitPrice=1500,UnitsInStock=2},
                new Product{ProductId=4,CategoryId=2, ProductName="Klavye",UnitPrice=150,UnitsInStock=65},
                new Product{ProductId=5,CategoryId=2, ProductName="Fare",UnitPrice=85,UnitsInStock=1},


            };
        }
        public void Add(Product product)
        {
            _products.Add(product);
        }

        public void Delete(Product product)
        {
            //Product productToDelete = null;
            //foreach (var p in _products)
            //{
            //    if (product.ProductId == p.ProductId)
            //    {
            //        productToDelete = p;
            //    }
           // }
            Product productToDelete = _products.SingleOrDefault(p=>p.ProductId==product.ProductId);
            //Yukarıdaki işlemde first de firstOrDefault ta kullansak olur 
            //SingleOrDefault genelde ID olan aramalrda kullanılır 
            //=> bu işaretin adı lambda dır yukarıdaki p bir takma isim dir ve yukarıdaki foreach ve içindeki işlemlerin aynısını singleOrDefault ve içindeki yapılar yapar 
            //SingleOrDelete() metodu tek tek dolaşamk için kullanılır  _products a uygulandığı için products ı tek tek gezmeye yarar 
            _products.Remove(product);// bu yapı bu  şekilde tek başına Linq olmadan kullanılamaz  silinmez çünkü referans tiptir. referans tiplerde referanslar farklıdır. bu yüzden silinmez. o yüzden LINQ kullanılır. 

        }

        public Product Get(Expression<Func<Product, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public List<Product> GetAll(Expression<Func<Product, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAllByCategory(int categoryId)
        {
           return  _products.Where(p=> p.CategoryId==categoryId).ToList();
            //where içindeki koşula uyanları yeni bir liste haline getiriyor buraya başka ekstra şartlar da yazılabilir 
        }

        public void Update(Product product)
        {
            //Gönderdiğim ürün id sine sahip ürünü bul demek Listenin içindeki 
            Product productToUpdate = _products.SingleOrDefault(p => p.ProductId == product.ProductId);
            productToUpdate.ProductName = product.ProductName;
            productToUpdate.CategoryId = product.CategoryId;
            productToUpdate.UnitPrice = product.UnitPrice;
            productToUpdate.UnitsInStock = product.UnitsInStock;
        }
    }
}
