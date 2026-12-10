using gymApi.Models;
using gymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymApi.Controller
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto dto)
        {
            try
            {
                var newLesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };

                _context.Lessons.Add(newLesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Új óra sikeresen létrehozva.", result = newLesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt a mentés során.", result = ex.Message });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> GetAllLessons()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (!lessons.Any())
                {
                    return StatusCode(404, new { message = "Nincsenek rögzített órák.", result = lessons });
                }

                return StatusCode(200, new { message = "Órák lekérdezve.", result = lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt a lekérdezés során.", result = ex.Message });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> GetLessonById([FromQuery] string id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú óra.", result = (object)null });
                }

                return StatusCode(200, new { message = "Óra lekérdezve.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt a lekérdezés során.", result = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateLesson([FromQuery] string id, [FromBody] UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nem található a módosítandó óra.", result = (object)null });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Óra sikeresen módosítva.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba a módosításnál.", result = ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] string id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nem található a törlendő óra.", result = (object)null });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Óra sikeresen törölve.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba a törlésnél.", result = ex.Message });
            }
        }
    }
}