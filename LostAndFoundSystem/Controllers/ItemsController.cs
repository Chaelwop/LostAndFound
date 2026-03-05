using Microsoft.AspNetCore.Mvc;
using LostAndFoundSystem.Models;
using LostAndFoundSystem.Services;

namespace LostAndFoundSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly StorageService _storage;

        public ItemsController(StorageService storage)
        {
            _storage = storage;
        }

        [HttpGet]
        public IActionResult GetItems()
        {
            var items = _storage.GetItems();
            return Ok(items);
        }

        [HttpPost]
        public IActionResult PostItem([FromBody] LostItem item)
        {
            _storage.SaveItem(item);
            return Ok(new { message = "Item reported successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteItem(int id)
        {
            _storage.DeleteItem(id);
            return Ok(new { message = "Item deleted successfully" });
        }
    }
}
