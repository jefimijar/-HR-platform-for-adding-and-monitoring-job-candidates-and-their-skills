namespace HR_app.Displays
{
    public class CandidateDisplay
    {
        public int Id { get; set; }
        public string Name { get; set; }    
        public DateTime? DateOfBirth { get; set; }
        public string ContactNumber { get; set; }
        public string Email   { get; set; }
        public List<string> NamesOfSkills { get; set; }
    }
}
