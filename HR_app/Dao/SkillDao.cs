using HR_app.Dao.IDao;
using HR_app.Models;
using HR_app.Models.DatabaseCommunication;
using HR_app.RequestModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace HR_app.Dao
{
    public class SkillDao : ISkillDao
    {
        private Context Context { get; set; }

        public SkillDao(Context context)
        {
            Context = context;
        }


        public async Task<bool> DeleteSkill(Skill skill)
        {
            try
            {
                Context.Skills.Remove(skill);
                await Context.SaveChangesAsync();
                return true;

             }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<Skill>> GetAllSkills()
        {
            try
            {
                return await Context.Skills
                                    .Include(c => c.Candidates)
                                    .ToListAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Skill> GetSkillById(int id)
        {
            try
            {
                return await Context.Skills
                                    .Include(c => c.Candidates)
                                    .Where (s => s.Id == id)
                                    .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Skill> GetSkillByName(string name)
        {
            try
            {
                return await Context.Skills
                                    .Include(c => c.Candidates)
                                    .Where (s => s.Name == name)
                                    .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Skill> AddSkill(Skill skill)
        {
            try
            {
                 Context.Skills.Add(skill);
                 await Context.SaveChangesAsync();
                 return skill;
            }
            catch (Exception e)
            {
                throw e;
            } 
        }

        public async Task<List<Skill>> AddSkills(List<Skill> skills)
        {
            try
            {
                foreach (var s in skills)
                {
                    Context.Skills.Add(s);
                    await Context.SaveChangesAsync();
                }

                return skills;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
