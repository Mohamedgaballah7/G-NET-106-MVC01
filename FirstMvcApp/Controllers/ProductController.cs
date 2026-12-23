using FirstMvcApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMvcApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public string GetString()
        {
            return "Hello, World!";
        }
        public JsonResult GetJson()
        {
           
            return Json(new Product[]
            {
                new Product { Id = 1, Name = "Product 1", Quantity = 10 },
                new Product { Id = 2, Name = "Product 2", Quantity = 20 },
                new Product { Id = 3, Name = "Product 3", Quantity = 30 },
                new Product { Id = 4, Name = "Product 4", Quantity = 40 },

            });
        }
        public IActionResult GetProductById(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Invalid product ID.");
            }
            else if(id > 4)
            {
                return NotFound("Product not found.");
            }
            else
            {
                return Ok(new Product { Id = id, Name = $"Product {id}", Quantity = id * 10 });
            }
        }
    }
}
