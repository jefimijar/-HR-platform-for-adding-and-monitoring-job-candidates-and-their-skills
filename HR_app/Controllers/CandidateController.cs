using HR_app.Dao;
using HR_app.Dao.IDao;
using HR_app.Models;
using HR_app.Models.DatabaseCommunication;
using HR_app.RequestModels;
using HR_app.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HR_app.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CandidateController : ControllerBase
    {
        public ICandidateService CandidateService { get; set; }
        public ISkillService SkillService { get; set; }
        public CandidateController(ICandidateService candidateService, ISkillService skillService) 
        {
            CandidateService = candidateService;
            SkillService = skillService;
        }

        [HttpGet]
        [Route("GetCandidateByName")]
        public async Task<ActionResult> GetCandidateByName(string name)
        {
            try
            {
                var result = await CandidateService.GetCandidateByName(name);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("GetCandidateById")]
        public async Task<ActionResult> GetCandidateById(int id)
        {
            try
            {
                var result = await CandidateService.GetCandidateById(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("GetCandidatesBySkill")]
        public async Task<ActionResult> GetCandidatesBySkill(string name)
        {
            try
            {
                var result = await CandidateService.GetCandidatesBySkill(name);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("GetCandidatesBySkills")]
        public async Task<ActionResult> GetCandidatesBySkills([FromQuery] List<string> namesOfSkills)
        {
            try
            {
                var result = await CandidateService.GetCandidatesBySkills(namesOfSkills);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpGet]
        [Route("GetCandidatesBySkillsAtLeastOne")]
        public async Task<ActionResult> GetCandidatesBySkillsAtLeastOne([FromQuery] List<string> namesOfSkills)
        {
            try
            {
                var result = await CandidateService.GetCandidatesBySkillsAtLeastOne(namesOfSkills);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("DeleteCandidate")]
        public async Task<ActionResult> DeleteCandidate(int id)
        {
            try
            {
                var result = await CandidateService.DeleteCandidate(id);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("AddCandidate")]
        public async Task<ActionResult> AddCandidate([FromBody] RequestCandidate requestCandidate)
        {
            try
            {
                var result = await CandidateService.AddCandidate(requestCandidate);
                
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPatch]
        [Route("AddSkillToCandidate/{candidateId}")]
        public async Task<ActionResult> AddSkillToCandidate (int candidateId,  [FromQuery] string nameOfSkill)
        {
            try
            {
                var result = await CandidateService.AddSkillToCandidate(candidateId, nameOfSkill);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPatch]
        [Route("RemoveSkillFromCandidate/{candidateId}")]
        public async Task<ActionResult> RemoveSkillFromCandidate(int candidateId, [FromQuery] string nameOfSkill)
        {
            try
            {
                var result = await CandidateService.RemoveSkillFromCandidate(candidateId, nameOfSkill);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("UpdateEntireCandidate/{candidateId}")]
        public async Task<ActionResult> UpdateEntireCandidate(int candidateId, [FromBody] RequestCandidate requestCandidate)
        {
            try
            {
                var result = await CandidateService.UpdateEntireCandidate(candidateId, requestCandidate);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
