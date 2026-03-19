using HR_app.Dao.IDao;
using HR_app.Displays;
using HR_app.Mappers;
using HR_app.Models;
using HR_app.Models.DatabaseCommunication;
using HR_app.RequestModels;
using HR_app.Services.Interfaces;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace HR_app.Services
{
    public class SkillService : ISkillService
    {
        private ISkillDao SkillDao { get; set; }
        private ICandidateDao CandidateDao { get; set; }

        public SkillService (ISkillDao skillDao, ICandidateDao candidateDao)
        {
            SkillDao = skillDao;
            CandidateDao = candidateDao;
        }
        public async Task<SkillDisplay> AddSkill(RequestSkill requestSkill)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(requestSkill.Name))
                {
                    throw new Exception("Skill must have a name!");
                }

                var skillCheck = await SkillDao.GetSkillByName(requestSkill.Name);

                if (skillCheck is not null)
                {
                    throw new Exception("The skill already exists!");
                }

                Skill skill = new Skill()
                {
                    Name = requestSkill.Name,
                };

                skill = await SkillDao.AddSkill(skill);
                //skill = await SkillDao.GetSkillById(skill.Id);
                //Console.WriteLine(skill.Id);

                return SkillMapper.SkillToSkillDisplay(skill);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<bool> DeleteSkill(int skillId)
        {
            try
            {
                var skill = await SkillDao.GetSkillById(skillId);
                if (skill == null)
                {
                    throw new Exception("Skill doesn't exist!");
                }

                List<Candidate> candidates = await CandidateDao.GetCandidatesBySkill(skill.Name);

                if (candidates.Count != 0)
                {   
                   throw new Exception("You can't delete skill. Some candidates have this skill.");
                }

                bool skillDeleted = await SkillDao.DeleteSkill(skill);
                return skillDeleted;
            }
            catch(Exception e)
            {
                throw e;
            }

            
        }

        public async Task<List<SkillDisplay>> GetAllSkills()
        {
            try
            {
                List<Skill> skills = await SkillDao.GetAllSkills();
                return SkillMapper.SkillToSkillDisplay(skills);
            }
            catch(Exception e)
            { 
                throw e; 
            }

        }

        public async Task<SkillDisplay> GetSkillById(int id)
        {
            try
            {
                var skill = await SkillDao.GetSkillById(id);
                if (skill == null)
                {
                    throw new Exception("Skill doesn't exist!");
                }
                return SkillMapper.SkillToSkillDisplay(skill);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public async Task<SkillDisplay> GetSkillByName(string name)
        {
            try
            {
                var skill = await SkillDao.GetSkillByName(name);
                if (skill == null)
                {
                    throw new Exception("Skill doesn't exist!");
                }
                return SkillMapper.SkillToSkillDisplay(skill);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public async Task<List<SkillDisplay>> AddSkills(List<RequestSkill> requestSkills)
        {
            try
            {
                List<Skill> skills = new List<Skill>();

                foreach (var rs in  requestSkills)
                {
                    if (string.IsNullOrWhiteSpace(rs.Name))
                    {
                        throw new Exception("Skill must have a name!");
                    }

                    var skillCheck = await SkillDao.GetSkillByName(rs.Name);

                    if (skillCheck is null)
                    {
                        //throw new Exception("The skill already exists!");
                        Skill skill = new Skill()
                        {
                            Name = rs.Name,
                        };

                        skill = await SkillDao.AddSkill(skill);
                        skills.Add(skill);
                    }
                    

                }

                return SkillMapper.SkillToSkillDisplay(skills);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
