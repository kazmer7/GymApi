using gymApi.Models;
using gymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == dto.MemberId);
                var lesson = await _context.Lessons.FindAsync(dto.LessonId);

                if (member == null || lesson == null)
                    return StatusCode(404, new { message = "Hibás tag vagy óra azonosító.", result = (object)null });

                if (member.Lessons.Any(l => l.Id == dto.LessonId))
                    return StatusCode(409, new { message = "A tag már jelentkezett erre az órára.", result = (object)null });

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres jelentkezés az órára.", result = member });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == dto.MemberId);
                var lesson = await _context.Lessons.FindAsync(dto.LessonId);

                if (member == null || lesson == null)
                    return StatusCode(404, new { message = "Hibás tag vagy óra azonosító.", result = (object)null });

                if (!member.Lessons.Any(l => l.Id == dto.LessonId))
                    return StatusCode(409, new { message = "Nincs ilyen összerendelés.", result = (object)null });

                var lessonToRemove = member.Lessons.First(l => l.Id == dto.LessonId);
                member.Lessons.Remove(lessonToRemove);

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Jelentkezés sikeresen törölve.", result = (object)null });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> GetAllMembersAndLessons()
        {
            try
            {
                var data = await _context.Members.Include(m => m.Lessons).ToListAsync();
                return StatusCode(200, new { message = "Adatok sikeresen lekérdezve.", result = data });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> GetMemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == id);
                if (member == null)
                    return StatusCode(404, new { message = "Nincs ilyen tag.", result = (object)null });

                return StatusCode(200, new { message = "Tag és órái lekérdezve.", result = member });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt.", result = ex.Message });
            }
        }
    }
}