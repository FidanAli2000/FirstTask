using Microsoft.AspNetCore.Mvc;
using FirstHwASP.Models.Entities;

namespace FirstHwASP.Controllers
{
    public class ProductController : Controller
    {
        static List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500 },
            new Product { Id = 2, Name = "Smartphone", Price = 800 },
            new Product { Id = 3, Name = "Tablet", Price = 400 }
        };

        [HttpGet]
        public IActionResult GetAllProduct()
        {
            return View(products); 
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            products.Add(product);
            return RedirectToAction("GetAllProduct"); 
        }

        [HttpGet]
        public IActionResult DeleteProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                products.Remove(product); 
            }

            return RedirectToAction("GetAllProduct");
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return RedirectToAction("GetAllProduct");
            }
            return View(product); 
        }

        [HttpPost]
        public IActionResult EditProduct(Product updatedProduct)
        {
            var oldProduct = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (oldProduct != null)
            {
                oldProduct.Name = updatedProduct.Name;
                oldProduct.Price = updatedProduct.Price;
            }

            return RedirectToAction("GetAllProduct");
        }
    }
}