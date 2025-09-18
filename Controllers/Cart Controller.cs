using AuthApi.Data;
using AuthApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost("submit")]
        public async Task<IActionResult> SubmitCart([FromBody] CartDto cartDto)
        {
            if (cartDto == null || cartDto.Items == null || !cartDto.Items.Any())
                return BadRequest(new { success = false, message = "Cart is empty or invalid." });

            var userExists = await _context.Users.AnyAsync(u => u.Id == cartDto.UserId);
            if (!userExists)
                return NotFound(new { success = false, message = "User not found." });

            var items = cartDto.Items.Select(i => new CartItem
            {
                ProductId = i.ProductId,
                Title = i.Title,
                Price = i.Price,
                Quantity = i.Quantity,
                UserId = cartDto.UserId 
            }).ToList();

            _context.CartItems.AddRange(items);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Cart items submitted successfully"
            });
        }
    }
}
