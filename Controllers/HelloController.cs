using Microsoft.AspNetCore.Mvc;
using netcore_app.Data;

namespace netcore_app.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController : ControllerBase
    {
        private readonly AppDbContext _db;

        public HelloController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var users = _db.Users.ToList();
            return Ok(users);
        }

        [HttpPost]
        public IActionResult Post([FromBody] User user)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
            return Ok(user);
        }
    }
}
