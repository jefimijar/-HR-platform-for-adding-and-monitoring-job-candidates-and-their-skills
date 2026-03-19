using HR_app.Displays;
using HR_app.Models;
using HR_app.RequestModels;

namespace HR_app.Services.Interfaces
{
    public interface ISkillService
    {
        public Task<SkillDisplay> AddSkill(RequestSkill requestSkill);
        public Task<List<SkillDisplay>> AddSkills(List<RequestSkill> requestSkills);
        public Task<SkillDisplay> GetSkillByName(string name);
        public Task<SkillDisplay> GetSkillById(int id);
        public Task<List<SkillDisplay>> GetAllSkills();
        public Task<bool> DeleteSkill(int skillId);
    }
}
