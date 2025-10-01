using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Bắt buộc phải có token mới truy cập
    public class UsersController : ControllerBase
    {
        private static List<string> users = new() { "Alice", "Bob", "Charlie" };

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            if (id < 0 || id >= users.Count)
                return NotFound();

            return Ok(users[id]);
        }

        [HttpPost]
        public IActionResult AddUser([FromBody] string name)
        {
            users.Add(name);
            return Ok(new { Message = "User added successfully", Users = users });
        }
    }
}
