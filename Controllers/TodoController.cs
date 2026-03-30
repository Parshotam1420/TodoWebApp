using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoWebApp.Data;
using TodoWebApp.Dto;
using TodoWebApp.Models;
using System.Security.Claims;

namespace TodoWebApp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔥 Protect all endpoints
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET USER ID FROM TOKEN
        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        // 🔹 CREATE TODO
        [HttpPost]
        public IActionResult Create(CreateTodoDto dto)
        {
            var userId = GetUserId();

            var todo = new TodoItem
            {
                Title = dto.Title,
                Description = dto.Description,
                UserId = userId
            };

            _context.Todos.Add(todo);
            _context.SaveChanges();

            return Ok(todo);
        }

        // 🔹 GET TODOS (WITH PAGINATION)
        [HttpGet]
        public IActionResult GetTodos(int page = 1, int limit = 10)
        {
            var userId = GetUserId();

            var query = _context.Todos.Where(t => t.UserId == userId);

            var total = query.Count();

            var todos = query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();

            return Ok(new
            {
                data = todos,
                page,
                limit,
                total
            });
        }

        // 🔹 UPDATE TODO
        [HttpPut("{id}")]
        public IActionResult Update(int id, CreateTodoDto dto)
        {
            var userId = GetUserId();

            var todo = _context.Todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
                return NotFound("Todo not found");

            // 🔥 OWNERSHIP CHECK
            if (todo.UserId != userId)
                return Forbid();

            todo.Title = dto.Title;
            todo.Description = dto.Description;

            _context.SaveChanges();

            return Ok(todo);
        }

        // 🔹 DELETE TODO
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var userId = GetUserId();

            var todo = _context.Todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
                return NotFound("Todo not found");

            // 🔥 OWNERSHIP CHECK
            if (todo.UserId != userId)
                return Forbid();

            _context.Todos.Remove(todo);
            _context.SaveChanges();

            return NoContent(); // 204
        }
    }
}