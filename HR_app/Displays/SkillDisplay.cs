namespace HR_app.Displays
{
    public class SkillDisplay
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CandidateForSkillsDisplay> ListOfCandidates { get; set; }
    }
}
