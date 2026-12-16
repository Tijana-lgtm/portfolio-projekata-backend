namespace Exam.App.Domain
{
    public class UserSummaryDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int CompletedCount { get; set; }
        public int InProgressCount { get; set; }
        public DateTime? LastCompletedAt { get; set; }
    }
}
