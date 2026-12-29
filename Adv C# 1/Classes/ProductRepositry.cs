using Adv_C__1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Classes
{
    public class ProductRepositry : IRepository<Product>
    {
        private  List<Product> _products = new List<Product>();
        public void Add(Product item) => _products.Add(item);
        public Product Get(int id) => _products.Find(p => p.Id == id);
        public List<Product> GetAll() => new List<Product>(_products);
        public void Remove(Product item) => _products.Remove(item);
    }
}
