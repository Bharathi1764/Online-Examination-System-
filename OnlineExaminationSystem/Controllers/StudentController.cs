using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExaminationSystem.Data;
using OnlineExaminationSystem.DTOs;
using OnlineExaminationSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OnlineExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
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

        [HttpGet("exams/{id}/questions")]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetExamQuestions(int id)
        {
            var questions = await _context.Questions
                .Where(q => q.ExamId == id)
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpPost("exams/{id}/submit")]
        public async Task<IActionResult> SubmitExam(int id, Dictionary<int, string> answers)
        {
            var exam = await _context.Exams.Include(e => e.Questions).FirstOrDefaultAsync(e => e.Id == id);
            if (exam == null)
            {
                return NotFound();
            }

            int score = 0;
            foreach (var question in exam.Questions)
            {
                if (answers.ContainsKey(question.Id) && answers[question.Id] == question.CorrectAnswer)
                {
                    score++;
                }
            }

            var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var result = new Result
            {
                StudentId = studentId,
                ExamId = id,
                Score = score
            };

            _context.Results.Add(result);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exam submitted successfully.", score });
        }

        [HttpGet("results")]
        public async Task<ActionResult<IEnumerable<ResultDto>>> GetResults()
        {
            var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var results = await _context.Results
                .Where(r => r.StudentId == studentId)
                .Select(r => new ResultDto
                {
                    Id = r.Id,
                    StudentId = r.StudentId,
                    StudentName = r.Student.Username,
                    ExamId = r.ExamId,
                    ExamName = r.Exam.Name,
                    Score = r.Score
                })
                .ToListAsync();

            return Ok(results);
        }
    }
}
