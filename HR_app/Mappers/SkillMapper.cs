using HR_app.Displays;
using HR_app.Models;
using HR_app.RequestModels;
using Microsoft.AspNetCore.Routing.Matching;

namespace HR_app.Mappers
{
    public class SkillMapper
    {
        public static SkillDisplay SkillToSkillDisplay (Skill skill)
        {
            if (skill is null) return null;

            return new SkillDisplay()
            {
                Id = skill.Id,
                Name = skill.Name,
                ListOfCandidates = skill.Candidates?
                     .Select(c => new CandidateForSkillsDisplay
                     {  Id = c.Id, 
                        Name = c.Name, 
                        DateOfBirth = c.DateOfBirth, 
                        ContactNumber = c.ContactNumber, 
                        Email = c.Email}).ToList()
            };
        }
        public static List<SkillDisplay> SkillToSkillDisplay (List<Skill> skills)
        {
            List<SkillDisplay> skillsDispay = new List<SkillDisplay>();

            foreach (var s in skills)
            {
                skillsDispay.Add(SkillToSkillDisplay(s));
            }

            return skillsDispay;
        }
    }
}
