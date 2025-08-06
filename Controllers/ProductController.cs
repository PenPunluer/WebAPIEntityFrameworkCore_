using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIEntityFrameworkCore.Models;

namespace WebAPIEntityFrameworkCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDdContext _dbContext;

        public ProductController(ApplicationDdContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _dbContext.Products.ToList();
            if (products == null || !products.Any())
            {
                return NotFound(new { message = "No products found." });
            }
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            foreach (var product in products)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    product.ImageUrl = $"{baseUrl}{product.ImageUrl}"; // Update the ImageUrl to include the full URL
                }
            }
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> PostProduct([FromForm] PostProduct product)
        {
            var file = product.Image;
            if (file == null || file.Length ==0)
            {
                return BadRequest(new {message = "Image file is required."});
            }
            string[] allowedExtensions = { "image/jpg", "image/jpeg", "image/png" };
            if (!allowedExtensions.Contains(file.ContentType))
            {
                return BadRequest(new {message = "Invalid image format. only JPG and JPEG are allowed."});
            }
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var newProduct = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Qty = product.Qty,
                ImageUrl = $"/images/{fileName}"
            };
            _dbContext.Products.Add(newProduct);
            await _dbContext.SaveChangesAsync();

            string ImageFullUrl = $"{Request.Scheme}://{Request.Host}{newProduct.ImageUrl}";
            newProduct.ImageUrl = ImageFullUrl; // Update the ImageUrl to include the full URL
            // return CreatedAtAction(nameof(GetAllProducts), new { product = newProduct});
            return CreatedAtAction(nameof(GetAllProducts), new { id = newProduct.Id }, newProduct);

        }

        [HttpPut]
        public async Task<IActionResult> PutProduct([FromForm] PutProduct product)
        {
            if (product.Id <= 0)
            {
                return BadRequest(new { message = "Id must be greater than 0." });
            }
            var existingProduct = await _dbContext.Products.FindAsync(product.Id);
            if (existingProduct == null)
            {
                return NotFound(new { message = "Product not found." });
            }
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Qty = product.Qty;
            if (product.Image != null && product.Image.Length > 0)
            {
                string[] allowedExtensions = { "image/jpg", "image/jpeg", "image/png" };
                if (!allowedExtensions.Contains(product.Image.ContentType))
                {
                    return BadRequest(new { message = "Invalid image format. only JPG and JPEG are allowed." });
                }
                
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }
                
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.Image.FileName);
                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await product.Image.CopyToAsync(stream);
                }

                // Delete the old image file if it exists
                if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                {
                    var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingProduct.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }
                existingProduct.ImageUrl = $"/images/{fileName}";
            }
            _dbContext.Products.Update(existingProduct);
            await _dbContext.SaveChangesAsync();
            var ImageFullUrl = $"{Request.Scheme}://{Request.Host}{existingProduct.ImageUrl}";
            existingProduct.ImageUrl = ImageFullUrl; // Update the ImageUrl to include the full URL
            return Accepted(new { message = "Product updated successfully.", product = existingProduct });
            
        }

        [HttpGet("{id}"), HttpGet("id/{id}")]
        public IActionResult GetProductById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Id must be greater than 0." });
            }
            var product = _dbContext.Products.Find(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found.",id });
            }
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            if (!string.IsNullOrEmpty(product.ImageUrl) && !product.ImageUrl.StartsWith("http"))
            {
                product.ImageUrl = $"{baseUrl}{product.ImageUrl}"; // Update the ImageUrl to include the full URL
            }
            return Ok(product);
        }

        [HttpGet("name/{name}")]
        public IActionResult GetProductByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "Name cannot be empty." });
            }
            var product = _dbContext.Products.FirstOrDefault(p => p.Name.ToLower() == name.ToLower());
            if (product == null)
            {
                return NotFound(new { message = "Product name not found.", name = name });
            }
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            if (!string.IsNullOrEmpty(product.ImageUrl) && !product.ImageUrl.StartsWith("http"))
            {
                product.ImageUrl = $"{baseUrl}{product.ImageUrl}"; // Update the ImageUrl to include the full URL
            }
            return Ok(product);
        }

        [HttpDelete("{id}"), HttpDelete("id/{id}")]
        
        public IActionResult DeleteProduct(string id) {
            if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out int productId) || productId <= 0)
            {
                return BadRequest(new { message = "Invalid Id." });
            }
            var product = _dbContext.Products.Find(productId);
            if (product == null)
            {
                return NotFound(new { message = "Product not found.", id });
            }
            // Delete the image file if it exists
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }
            _dbContext.Products.Remove(product);
            _dbContext.SaveChanges();
            return Accepted(new { message = "Product deleted successfully.", id = id });
        }

    }
}
