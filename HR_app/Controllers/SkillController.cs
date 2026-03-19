using HR_app.Dao.IDao;
using HR_app.Models;
using HR_app.RequestModels;
using HR_app.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HR_app.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SkillController : ControllerBase
    {
        public ISkillService SkillService { get; set; }

        public SkillController(ISkillService skillService)
        {
            SkillService = skillService;
        }

        [HttpGet]
        [Route("GetSkillByName")]
        public async Task<ActionResult> GetSkillByName (string name)
        {
            try
            {
                var result = await SkillService.GetSkillByName(name);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("GetSkillById")]
        public async Task<ActionResult> GetSkillById(int id)
        {
            try
            {
                var result = await SkillService.GetSkillById(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("GetAllSkills")]
        public async Task<ActionResult> GetAllSkills()
        {
            try
            {
                var result = await SkillService.GetAllSkills();

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("AddSkill")]
        public async Task<ActionResult> AddSkill([FromBody]RequestSkill requestSkill)
        {
            try
            {
                
                var result = await SkillService.AddSkill(requestSkill);

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("AddSkills")]
        public async Task<ActionResult> AddSkills([FromBody] List<RequestSkill> requestSkills)
        {
            try
            {

                var result = await SkillService.AddSkills(requestSkills);

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("DeleteSkill")]
        public async Task<ActionResult> DeleteSkill(int id)
        {
            try
            {
                var result = await SkillService.DeleteSkill(id);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
