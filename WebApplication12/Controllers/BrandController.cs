using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication12.Model;
using WebApplication12.Model.Data;

namespace WebApplication12.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController 
        (NewApiDb _context)
        
       : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var brands = _context.brands.Include(b => b.models).ToList();
            var brandreturndto = brands.Select(b => new ReturnBrandDto
            {
                Name = b.Name,
                Country = b.Country,
                modelDtoInBrands = b.models.Select(m => new  ModelDtoInBrand
                {
                    Name = m.Name
                }).ToList()
            }).ToList();
            return Ok(brandreturndto);
        }
        [HttpPost]
        public IActionResult Create(CreateBrandDto createBrandDto)
        {
            var brand = new Brand
            {
                Name = createBrandDto.Name,
                Country = createBrandDto.Country
            };
            _context.brands.Add(brand);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Brand brand)
        {
            var existingBrand = _context.brands.Find(id);
            if (existingBrand == null)
            {
                return NotFound();
            }
            existingBrand.Name = brand.Name;
            existingBrand.Country = brand.Country;
            _context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var brand = _context.brands.Find(id);
            if (brand == null)
            {
                return NotFound();
            }
            _context.brands.Remove(brand);
            _context.SaveChanges();
            return NoContent();
        }
        [HttpPatch("{id}")]
        public IActionResult UpdatePiece(int id, Brand brand)
        {
            var existingBrand = _context.brands.Find(id);
            if (existingBrand == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(brand.Name))
            {
                existingBrand.Name = brand.Name;
            }
            if (!string.IsNullOrEmpty(brand.Country))
            {
                existingBrand.Country = brand.Country;
            }
            _context.SaveChanges();
            return NoContent();
        }
        [HttpPost]
        public IActionResult GetById(int id)
        {
            var brand = _context.brands.Find(id);
            if (brand == null)
            {
                return NotFound();
            }
            return Ok(brand);
        }

    }
}
