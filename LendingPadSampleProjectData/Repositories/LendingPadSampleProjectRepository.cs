using LendingPadSampleProject.Data.Interface;
using LendingPadSampleProject.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LendingPadSampleProject.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public Order Create(Order order)
        {
            order.Id = _orders.Count + 1;
            _orders.Add(order);
            return order;
        }

        public void Delete(int id)
        {
            var o = Get(id);
            if (o != null) _orders.Remove(o);
        }

        public Order? Get(int id) => _orders.FirstOrDefault(x => x.Id == id);

        public IEnumerable<Order> GetAll() => _orders;

        public void Update(Order order)
        {
            var existing = Get(order.Id);
            if (existing == null) return;
            existing.ProductId = order.ProductId;
            existing.Quantity = order.Quantity;
        }
    }
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public Product Create(Product product)
        {
            product.Id = _products.Count + 1;
            _products.Add(product);
            return product;
        }

        public void Delete(int id)
        {
            var p = Get(id);
            if (p != null) _products.Remove(p);
        }

        public Product? Get(int id) => _products.FirstOrDefault(x => x.Id == id);

        public IEnumerable<Product> GetAll() => _products;

        public void Update(Product product)
        {
            var existing = Get(product.Id);
            if (existing == null) return;
            existing.Name = product.Name;
            existing.Price = product.Price;
        }
    }
}
