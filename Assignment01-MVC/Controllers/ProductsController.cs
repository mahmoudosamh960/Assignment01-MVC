using Microsoft.AspNetCore.Mvc;
using Assignment01_MVC.Data;
using Assignment01_MVC.Models;

namespace Assignment01_MVC.Controllers;

public class ProductsController : Controller
{
    private readonly ProductStore productStore = new ProductStore();

    public IActionResult Index()
    {
        List<Product> products = productStore.GetAll();

        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = productStore.GetById(id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    public JsonResult GetProduct()
    {
        return Json(new { Id = 1, Name = "Laptop" });
    }

    public IActionResult Product(int id)
    {
        if (id > 100)
        {
            return NotFound();
        }

        if (id == 42)
        {
            return RedirectToAction("Index");
        }

        return Json(new { Id = id });
    }

    [NonAction]
    public string ControllerNote()
    {
        return "This method is not an action.";
    }
}
