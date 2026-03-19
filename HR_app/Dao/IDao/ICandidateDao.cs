using HR_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HR_app.Dao.IDao
{
    public interface ICandidateDao
    {
        public Task<Candidate> AddCandidate(Candidate candidate);
        public Task<Candidate> GetCandidateByName(string name);
        public Task<Candidate> GetCandidateById(int id);
        public Task<Candidate> GetCandidateByEmail(string email);
        public Task<Candidate> GetCandidateByContactNumber(string contactNumber);
        public Task<List<Candidate>> GetCandidatesBySkill(string name);
        public Task<List<Candidate>> GetCandidatesBySkills(List<string> namesOfSkills);
        public Task<List<Candidate>> GetCandidatesBySkillsAtLeastOne(List<string> namesOfSkills);
        public Task<Candidate> UpdateCandidate(Candidate candidate);
        public Task<bool> DeleteCandidate(Candidate candidate);
    }
}
