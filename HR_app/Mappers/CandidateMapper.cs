using HR_app.Displays;
using HR_app.Models;

namespace HR_app.Mappers
{
    public class CandidateMapper
    {
        public static CandidateDisplay CandidateToCandidateDisplay(Candidate candidate)
        {
            if (candidate is null) return null;

            return new CandidateDisplay()
            {
                Id = candidate.Id,
                Name = candidate.Name,
                DateOfBirth = candidate.DateOfBirth,
                ContactNumber = candidate.ContactNumber,
                Email = candidate.Email,
                NamesOfSkills = candidate.Skills?.Select(s => s.Name).ToList()
            };
        }

        public static List<CandidateDisplay> CandidateToCandidateDisplay(List<Candidate> candidates)
        {
            List<CandidateDisplay> candidatesDispay = new List<CandidateDisplay>();

            foreach(var c in candidates)
            {
                candidatesDispay.Add(CandidateToCandidateDisplay(c));
            }

            return candidatesDispay;
        }
    }
}
