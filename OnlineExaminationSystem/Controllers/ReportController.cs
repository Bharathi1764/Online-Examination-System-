using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OnlineExaminationSystem.Data;
using OnlineExaminationSystem.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Teacher")]
    public class ReportController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("results/{examId}/pdf")]
        public async Task<IActionResult> GetResultsPdf(int examId)
        {
            var results = await _context.Results
                .Where(r => r.ExamId == examId)
                .Include(r => r.Student)
                .Include(r => r.Exam)
                .ToListAsync();

            if (!results.Any())
            {
                return NotFound("No results found for this exam.");
            }

            var stream = new MemoryStream();
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            document.Add(new Paragraph($"Exam Results: {results.First().Exam.Name}"));

            var table = new Table(3, false);
            table.AddHeaderCell("Student ID");
            table.AddHeaderCell("Student Name");
            table.AddHeaderCell("Score");

            foreach (var result in results)
            {
                table.AddCell(result.Student.Id.ToString());
                table.AddCell(result.Student.Username);
                table.AddCell(result.Score.ToString());
            }

            document.Add(table);
            document.Close();

            return File(stream.ToArray(), "application/pdf", $"exam_{examId}_results.pdf");
        }

        [HttpGet("results/{examId}/excel")]
        public async Task<IActionResult> GetResultsExcel(int examId)
        {
            var results = await _context.Results
                .Where(r => r.ExamId == examId)
                .Include(r => r.Student)
                .Include(r => r.Exam)
                .ToListAsync();

            if (!results.Any())
            {
                return NotFound("No results found for this exam.");
            }

            var stream = new MemoryStream();
            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets.Add("Results");

                worksheet.Cells[1, 1].Value = "Student ID";
                worksheet.Cells[1, 2].Value = "Student Name";
                worksheet.Cells[1, 3].Value = "Score";

                int row = 2;
                foreach (var result in results)
                {
                    worksheet.Cells[row, 1].Value = result.Student.Id;
                    worksheet.Cells[row, 2].Value = result.Student.Username;
                    worksheet.Cells[row, 3].Value = result.Score;
                    row++;
                }

                package.Save();
            }

            stream.Position = 0;
            string excelName = $"exam_{examId}_results.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
    }
}
