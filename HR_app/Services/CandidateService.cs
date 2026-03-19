using HR_app.Dao.IDao;
using HR_app.Displays;
using HR_app.Mappers;
using HR_app.Models;
using HR_app.RequestModels;
using HR_app.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace HR_app.Services
{
    public class CandidateService : ICandidateService
    {
        private ISkillDao SkillDao { get; set; }
        private ICandidateDao CandidateDao { get; set; }

        public CandidateService(ISkillDao skillDao, ICandidateDao candidateDao)
        {
            SkillDao = skillDao;
            CandidateDao = candidateDao;
        }

        public async Task<CandidateDisplay> AddCandidate(RequestCandidate requestCandidate)
        {
            if (string.IsNullOrWhiteSpace(requestCandidate.Name))
            {
                throw new Exception("Candidate must have a name!");
            }

            if (string.IsNullOrWhiteSpace(requestCandidate.ContactNumber))
            {
                throw new Exception("Candidate must have a contact number!");
            }

            if (string.IsNullOrWhiteSpace(requestCandidate.Email))
            {
                throw new Exception("Candidate must have an email!");
            }

            if (! new EmailAddressAttribute().IsValid(requestCandidate.Email))
            {
                throw new Exception("Invalid email format!");
            }

            var phonePattern = @"^\+?\d{6,15}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(requestCandidate.ContactNumber, phonePattern))
            {
                throw new Exception("Invalid contact number format!");
            }

            var emailCheck = await CandidateDao.GetCandidateByEmail(requestCandidate.Email);
            if (emailCheck != null)
            {
                throw new Exception("A candidate with this email already exists!");
            }

            var contactNumberCheck =await CandidateDao.GetCandidateByContactNumber(requestCandidate.ContactNumber);
            if (contactNumberCheck != null)
            {
                throw new Exception("A candidate with this contact number already exists!");
            }
            //throw new NotImplementedException();
            var skillsForAdd = new List<Skill>();

            foreach (var s in requestCandidate.Skills.DistinctBy(x => x.Name))
            {
                var skillInDatabase = await SkillDao.GetSkillByName(s.Name);

                //System.Diagnostics.Debug.WriteLine("skillInDatabase {skillInDatabase}");

                if (skillInDatabase != null)
                {
                    skillsForAdd.Add(skillInDatabase);
                    //System.Diagnostics.Debug.WriteLine("skillInDatabase je dodat u listu skillsForAdd {skillsForAdd}");
                }
                else
                {
                    var newSkill = new Skill { Name = s.Name };
                    var skillAdded = await SkillDao.AddSkill(newSkill);

                    //System.Diagnostics.Debug.WriteLine("skillsForAdd  je dodat u bazu {skillsForAdd}");
                    skillsForAdd.Add(skillAdded);
                }
            }

            var newCandidate = new Candidate
            {
                Name = requestCandidate.Name,
                ContactNumber = requestCandidate.ContactNumber,
                Email = requestCandidate.Email,
                DateOfBirth = requestCandidate.DateOfBirth,
                Skills = skillsForAdd,
            };
            newCandidate = await CandidateDao.AddCandidate(newCandidate);
            return CandidateMapper.CandidateToCandidateDisplay(newCandidate);

        }

        public async Task<CandidateDisplay> GetCandidateByName(string name)
        {
            try
            {
                var candidate = await CandidateDao.GetCandidateByName(name);
                if (candidate == null)
                {
                    throw new Exception("Candidate doesn't exist!");
                }

                return CandidateMapper.CandidateToCandidateDisplay(candidate);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<CandidateDisplay> GetCandidateById(int id)
        {
            try
            {
                var candidate = await CandidateDao.GetCandidateById(id);
                if (candidate == null)
                {
                    throw new Exception("Candidate doesn't exist!");
                }

                return CandidateMapper.CandidateToCandidateDisplay(candidate);

            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public async Task<List<CandidateDisplay>> GetCandidatesBySkill(string name)
        {
            try
            {
                List<Candidate> candidates = await CandidateDao.GetCandidatesBySkill(name);

                return CandidateMapper.CandidateToCandidateDisplay(candidates);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<bool> DeleteCandidate(int candidateId)
        {
            try
            {
                var candidate = await CandidateDao.GetCandidateById(candidateId);
                if (candidate == null)
                {
                    throw new Exception("Candidate doesn't exist!");
                }

                bool candidateDeleted = await CandidateDao.DeleteCandidate(candidate);
                return candidateDeleted;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<CandidateDisplay>> GetCandidatesBySkills(List<string> namesOfSkills)
        {
            try
            {
                List<Candidate> candidates = await CandidateDao.GetCandidatesBySkills(namesOfSkills);

                return CandidateMapper.CandidateToCandidateDisplay(candidates);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<CandidateDisplay>> GetCandidatesBySkillsAtLeastOne(List<string> namesOfSkills)
        {
            try
            {
                List<Candidate> candidates = await CandidateDao.GetCandidatesBySkillsAtLeastOne(namesOfSkills);

                return CandidateMapper.CandidateToCandidateDisplay(candidates);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<CandidateDisplay> AddSkillToCandidate(int candidateId, string nameOfSkill)
        {
            try
            {
                var candidate = await CandidateDao.GetCandidateById(candidateId);
                if (candidate == null)
                {
                    throw new Exception("Candidate doesn't exist!");
                }
                if (candidate.Skills == null)
                    candidate.Skills = new List<Skill>();

                var skill = await SkillDao.GetSkillByName(nameOfSkill);

                if (skill == null)
                {
                    var newSkill = new Skill { Name = nameOfSkill };
                    skill = await SkillDao.AddSkill(newSkill);
                }
                
                if (! candidate.Skills.Any(s => s.Id == skill.Id))
                {
                    candidate.Skills.Add(skill);
                }
                else
                {
                    throw new Exception("Candidate already has that skill!");
                }


                    var updatedCandidate = await CandidateDao.UpdateCandidate(candidate);
                return CandidateMapper.CandidateToCandidateDisplay(updatedCandidate);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<CandidateDisplay> RemoveSkillFromCandidate(int candidateId, string nameOfSkill)
        {
            try
            {
                var candidate = await CandidateDao.GetCandidateById(candidateId);
                if (candidate == null)
                {
                    throw new Exception("Candidate doesn't exist!");
                }

                var skill = candidate.Skills.FirstOrDefault(s => s.Name == nameOfSkill);

                if (skill != null)
                {
                    candidate.Skills.Remove(skill);
                }
                else
                {
                    throw new Exception("Candidate doesn't have that skill!");
                }

                var updatedCandidate = await CandidateDao.UpdateCandidate(candidate);
                return CandidateMapper.CandidateToCandidateDisplay(updatedCandidate);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<CandidateDisplay> UpdateEntireCandidate(int candidateId, RequestCandidate requestCandidate)
        {
            try 
            {
                var candidate = await CandidateDao.GetCandidateById(candidateId);
                if (candidate == null)
                {
                    throw new Exception("Candidate doesn't exist!");
                }

                if (string.IsNullOrWhiteSpace(requestCandidate.Name))
                {
                    throw new Exception("Candidate must have a name!");
                }

                if (string.IsNullOrWhiteSpace(requestCandidate.ContactNumber))
                {
                    throw new Exception("Candidate must have a contact number!");
                }

                if (string.IsNullOrWhiteSpace(requestCandidate.Email))
                {
                    throw new Exception("Candidate must have an email!");
                }

                if (!new EmailAddressAttribute().IsValid(requestCandidate.Email))
                {
                    throw new Exception("Invalid email format!");
                }

                var phonePattern = @"^\+?\d{6,15}$";
                if (!System.Text.RegularExpressions.Regex.IsMatch(requestCandidate.ContactNumber, phonePattern))
                {
                    throw new Exception("Invalid contact number format!");
                }

                candidate.Name = requestCandidate.Name;
                candidate.DateOfBirth = requestCandidate.DateOfBirth;
                candidate.Email = requestCandidate.Email;
                candidate.ContactNumber = requestCandidate.ContactNumber;

                var newSkills = new List<Skill>();
                foreach (var s in requestCandidate.Skills.DistinctBy(x => x.Name))
                {
                    var skill = await SkillDao.GetSkillByName(s.Name);

                    if (skill == null)
                    {
                        skill = await SkillDao.AddSkill(new Skill { Name = s.Name });
                    }
                    newSkills.Add(skill);
                }

                candidate.Skills = newSkills;

                var updatedCandidate = await CandidateDao.UpdateCandidate(candidate);
                return CandidateMapper.CandidateToCandidateDisplay(updatedCandidate);

            }
            catch (Exception e)
            {
                throw e;
            }
                
        }
    }
}
