namespace Exam.App.Domain
{
    public class ProjectSkill
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int SkillId { get; set; }
        public Skill Skill { get; set; }
        public string Description { get; set; }
    }
}
