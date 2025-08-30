using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExaminationSystem.Data;
using OnlineExaminationSystem.DTOs;
using OnlineExaminationSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher")]
    public class TeacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TeacherController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("exams")]
        public async Task<ActionResult<IEnumerable<ExamDto>>> GetExams()
        {
            var exams = await _context.Exams
                .Select(e => new ExamDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Duration = e.Duration,
                    NumberOfQuestions = e.Questions.Count
                })
                .ToListAsync();

            return Ok(exams);
        }

        [HttpGet("exams/{id}")]
        public async Task<ActionResult<ExamDto>> GetExam(int id)
        {
            var exam = await _context.Exams
                .Where(e => e.Id == id)
                .Select(e => new ExamDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Duration = e.Duration,
                    NumberOfQuestions = e.Questions.Count
                })
                .FirstOrDefaultAsync();

            if (exam == null)
            {
                return NotFound();
            }

            return Ok(exam);
        }

        [HttpPost("exams")]
        public async Task<ActionResult<ExamDto>> CreateExam(ExamDto examDto)
        {
            var exam = new Exam
            {
                Name = examDto.Name,
                Duration = examDto.Duration
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            examDto.Id = exam.Id;

            return CreatedAtAction(nameof(GetExam), new { id = exam.Id }, examDto);
        }

        [HttpPut("exams/{id}")]
        public async Task<IActionResult> UpdateExam(int id, ExamDto examDto)
        {
            if (id != examDto.Id)
            {
                return BadRequest();
            }

            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return NotFound();
            }

            exam.Name = examDto.Name;
            exam.Duration = examDto.Duration;

            _context.Entry(exam).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Exams.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("exams/{id}")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return NotFound();
            }

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("questions")]
        public async Task<ActionResult<QuestionDto>> AddQuestion(QuestionDto questionDto)
        {
            var exam = await _context.Exams.FindAsync(questionDto.ExamId);
            if (exam == null)
            {
                return BadRequest("Invalid Exam ID.");
            }

            var question = new Question
            {
                Text = questionDto.Text,
                OptionA = questionDto.OptionA,
                OptionB = questionDto.OptionB,
                OptionC = questionDto.OptionC,
                OptionD = questionDto.OptionD,
                CorrectAnswer = questionDto.CorrectAnswer,
                ExamId = questionDto.ExamId
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            questionDto.Id = question.Id;

            return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, questionDto);
        }

        [HttpGet("questions/{id}")]
        public async Task<ActionResult<QuestionDto>> GetQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);

            if (question == null)
            {
                return NotFound();
            }

            var questionDto = new QuestionDto
            {
                Id = question.Id,
                Text = question.Text,
                OptionA = question.OptionA,
                OptionB = question.OptionB,
                OptionC = question.OptionC,
                OptionD = question.OptionD,
                CorrectAnswer = question.CorrectAnswer,
                ExamId = question.ExamId
            };

            return Ok(questionDto);
        }
    }
}
