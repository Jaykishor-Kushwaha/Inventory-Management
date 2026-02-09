using Microsoft.AspNetCore.Mvc;
using Inventory_Management.Interfaces;
using Inventory_Management.Models;
using Inventory_Management.Responses;

namespace Inventory_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IGenericRepository<Category> _repository;

        public CategoryController(IGenericRepository<Category> repository)
        {
            _repository = repository;
        }

        // GET: api/category
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _repository.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<Category>>(
                true,
                "Categories fetched successfully",
                categories
            ));
        }

        // GET: api/category/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {


            var category = await _repository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound(new ApiResponse<Category>(
                    false,
                    "Category not found",
                    null
                ));
            }


            return Ok(new ApiResponse<Category>(
                true,
                "Category fetched successfully",
                category
            ));

        }

        // POST: api/category
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            await _repository.AddAsync(category);
            await _repository.SaveAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                new ApiResponse<Category>(
                    true,
                    "Category created successfully",
                    category
                )
            );
        }

        // PUT: api/category/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Category category)
        {
            var existingCategory = await _repository.GetByIdAsync(id);

            if (existingCategory == null)
            {
                return NotFound(new ApiResponse<Category>(
                    false,
                    "Category not found",
                    null
                ));
            }

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            _repository.Update(existingCategory);
            await _repository.SaveAsync();

            return Ok(new ApiResponse<Category>(
                true,
                "Category updated successfully",
                existingCategory
            ));
        }

        // DELETE: api/category/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingCategory = await _repository.GetByIdAsync(id);

            if (existingCategory == null)
            {
                return NotFound(new ApiResponse<Category>(
                    false,
                    "Category not found",
                    null
                ));
            }

            _repository.Delete(existingCategory);
            await _repository.SaveAsync();

            return Ok(new ApiResponse<string>(
                true,
                "Category deleted successfully",
                null
            ));
        }
    }
}
