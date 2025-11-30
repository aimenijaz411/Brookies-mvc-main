using Brookies.Models;

namespace Brookies.Interfaces
{
    public interface IProductRepository
    {
        public List<Product> GetAll();
        Product GetById(int id);
        public void Add(Product product);
        public void Update(Product product);
        public void Delete(int id);
    }
}
