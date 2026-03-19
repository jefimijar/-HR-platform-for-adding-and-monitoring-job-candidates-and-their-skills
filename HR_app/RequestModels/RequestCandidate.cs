
namespace HR_app.RequestModels
{
    public class RequestCandidate
    {
        public string Name { get; set; }
        public DateTime? DateOfBirth  { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public List<RequestSkill> Skills { get; set; }
    }
}
