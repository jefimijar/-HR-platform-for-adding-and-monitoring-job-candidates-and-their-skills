using HR_app.Dao.IDao;
using HR_app.Models;
using HR_app.Models.DatabaseCommunication;
using Microsoft.EntityFrameworkCore;

namespace HR_app.Dao
{
    public class CandidateDao : ICandidateDao
    {
        private Context Context { get; set; }

        public CandidateDao(Context context)
        {
            Context = context;
        }


        public async Task<Candidate?> GetCandidateById(int id)
        {
            try
            {
                return await Context.Candidates
                                    .Include(c => c.Skills)
                                    .Where(c => c.Id == id)
                                    .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Candidate?> GetCandidateByName(string name)
        {
            try
            {
                return await Context.Candidates
                                    .Include(c => c.Skills)
                                    .Where(c => c.Name == name)
                                    .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<Candidate>> GetCandidatesBySkill(string name)
        {
            try
            {
                var candidates = await Context.Candidates
                                    .Include(c => c.Skills)
                                    .Where(c => c.Skills.Any(s => s.Name == name))
                                    .ToListAsync();
                return candidates;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<bool> DeleteCandidate(Candidate candidate)
        {
            try
            {
                    Context.Candidates.Remove(candidate);
                    await Context.SaveChangesAsync();
                    return true;
                
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Candidate> AddCandidate(Candidate candidate)
        {
            try
            {
     
                
                foreach (var skill in candidate.Skills)
                {
                    if (Context.Entry(skill).State == EntityState.Detached)
                    {
                        Context.Attach(skill); 
                    }
                }

                Context.Candidates.Add(candidate);
                await Context.SaveChangesAsync();
                var createdCandidate = await Context.Candidates
                                           .Include(c => c.Skills)
                                           .FirstOrDefaultAsync(c => c.Id == candidate.Id);
                return createdCandidate;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        

        public async Task<Candidate> UpdateCandidate(Candidate candidate)
        {
            try
            {
                Context.Candidates.Update(candidate);
                await Context.SaveChangesAsync();

                var updatedCandidate = await Context.Candidates
                                           .Include(c => c.Skills)
                                           .FirstOrDefaultAsync(c => c.Id == candidate.Id);
                return updatedCandidate;


            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<Candidate>> GetCandidatesBySkills(List<string> namesOfSkills)
        {
            try
            {
                var candidates = await Context.Candidates
                                    .Include(c => c.Skills)
                                    .Where(c => namesOfSkills.All(sn => c.Skills.Any(s => s.Name == sn)))
                                    .ToListAsync();
                return candidates;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<Candidate>> GetCandidatesBySkillsAtLeastOne(List<string> namesOfSkills)
        {
            try
            {
                var candidates = await Context.Candidates
                                    .Include(c => c.Skills)
                                    .Where(c => c.Skills.Any(s => namesOfSkills.Contains(s.Name)))
                                    .ToListAsync();
                return candidates;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<Candidate> GetCandidateByEmail(string email)
        {
            try
            {
                return await Context.Candidates
                       .Include(c => c.Skills)
                       .Where(c => c.Email == email)
                       .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
            
        }

        public async Task<Candidate> GetCandidateByContactNumber(string contactNumber)
        {
            try
            {
                return await Context.Candidates
                       .Include(c => c.Skills)
                       .Where(c => c.ContactNumber == contactNumber)
                       .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
            
        }
    }
}
