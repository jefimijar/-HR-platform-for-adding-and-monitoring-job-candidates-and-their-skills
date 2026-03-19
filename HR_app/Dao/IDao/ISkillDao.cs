using HR_app.Models;
using HR_app.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HR_app.Dao.IDao
{
    public interface ISkillDao
    {
        public Task<Skill> AddSkill(Skill skill);
        public Task<List<Skill>> AddSkills(List<Skill> skills);
        public Task<Skill> GetSkillByName(string name);
        public Task<Skill> GetSkillById(int id);
        public Task<List<Skill>> GetAllSkills();
        public Task<bool> DeleteSkill(Skill skill);
    }
}
