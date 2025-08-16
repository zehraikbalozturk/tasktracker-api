using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Models;
using TaskTracker.Api.Data;
using System.Linq;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TasksController(AppDbContext db)
        {
            _db = db;
        }

        // Tüm görevleri listele
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _db.Tasks.ToList();
            return Ok(list);
        }

        // Tek görev getir
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var t = _db.Tasks.Find(id);
            if (t is null) return NotFound(new { message = "Görev bulunamadı." });
            return Ok(t);
        }

        // Yeni görev ekle
        [HttpPost]
        public IActionResult Create([FromBody] TaskItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
                return BadRequest(new { message = "Title (başlık) boş olamaz." });

            _db.Tasks.Add(item);
            _db.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        // Görev güncelle
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] TaskItem updated)
        {
            var t = _db.Tasks.Find(id);
            if (t is null) return NotFound(new { message = "Görev bulunamadı." });

            if (string.IsNullOrWhiteSpace(updated.Title))
                return BadRequest(new { message = "Title (başlık) boş olamaz." });

            t.Title = updated.Title;
            t.IsDone = updated.IsDone;
            _db.SaveChanges();

            return NoContent();
        }

        // Görev sil
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var t = _db.Tasks.Find(id);
            if (t is null) return NotFound(new { message = "Görev bulunamadı." });

            _db.Tasks.Remove(t);
            _db.SaveChanges();

            return NoContent();
        }
    }
}
