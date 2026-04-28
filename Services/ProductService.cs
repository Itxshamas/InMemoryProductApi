using InMemoryProductApi.Models;

namespace InMemoryProductApi.Services
{
    public class ProductService : IProductService
    {
        private static List<Product> _products = new List<Product>();
        private static int _nextId = 1;

        // Get All
        public List<Product> GetAll()
        {
            return _products;
        }

        // Get By Id
        public Product GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        // Add
        public Product Add(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return product;
        }

        // Update
        public bool Update(int id, Product updatedProduct)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);

            if (existing == null)
                return false;

            existing.Name = updatedProduct.Name;
            existing.Price = updatedProduct.Price;

            return true;
        }

        // Delete
        public bool Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return false;

            _products.Remove(product);
            return true;
        }
    }
}