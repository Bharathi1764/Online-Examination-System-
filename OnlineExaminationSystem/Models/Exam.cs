using System.ComponentModel.DataAnnotations;

namespace OnlineExaminationSystem.Models
{
    public class Exam
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public int Duration { get; set; } // in minutes

        public ICollection<Question> Questions { get; set; }
    }
}
