using HR_app.Displays;
using HR_app.Models;
using HR_app.RequestModels;
using Microsoft.AspNetCore.Mvc;

namespace HR_app.Services.Interfaces
{
    public interface ICandidateService
    {
        public Task<CandidateDisplay> AddCandidate(RequestCandidate requestCandidate);
        public Task<CandidateDisplay> GetCandidateByName(string name);
        public Task<CandidateDisplay> GetCandidateById(int id);
        public Task<List<CandidateDisplay>> GetCandidatesBySkill(string name);
        public Task<List<CandidateDisplay>> GetCandidatesBySkills(List<string> namesOfSkills);
        public Task<List<CandidateDisplay>> GetCandidatesBySkillsAtLeastOne(List<string> namesOfSkills);
        public Task<CandidateDisplay> AddSkillToCandidate(int candidateId, string nameOfSkill);
        public Task<CandidateDisplay> RemoveSkillFromCandidate(int candidateId, string nameOfSkill);
        public Task<CandidateDisplay> UpdateEntireCandidate(int candidateId, RequestCandidate requestCandidate);
        public Task<bool> DeleteCandidate(int candidateId);
    }
}
