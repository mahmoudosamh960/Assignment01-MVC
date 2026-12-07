using Assignment01_MVC.Models;

namespace Assignment01_MVC.Data;

public class ProductStore
{
    private readonly List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 15000 },
        new Product { Id = 2, Name = "Mouse", Price = 350 },
        new Product { Id = 3, Name = "Keyboard", Price = 750 },
        new Product { Id = 4, Name = "Monitor", Price = 4200 }
    };

    public List<Product> GetAll()
    {
        return products;
    }

    public Product? GetById(int id)
    {
        return products.FirstOrDefault(p => p.Id == id);
    }


}