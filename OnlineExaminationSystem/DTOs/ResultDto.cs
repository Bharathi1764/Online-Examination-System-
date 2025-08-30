namespace OnlineExaminationSystem.DTOs
{
    public class ResultDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int Score { get; set; }
    }
}
