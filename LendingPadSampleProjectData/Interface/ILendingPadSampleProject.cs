using LendingPadSampleProject.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LendingPadSampleProject.Data.Interface
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        Order? Get(int id);
        Order Create(Order order);
        void Update(Order order);
        void Delete(int id);
    }
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? Get(int id);
        Product Create(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
