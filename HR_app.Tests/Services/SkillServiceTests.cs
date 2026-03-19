using Azure.Core;
using HR_app.Dao.IDao;
using HR_app.Models;
using HR_app.RequestModels;
using HR_app.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_app.Tests.Services
{
    public class SkillServiceTests
    {
        [Fact]
        public async Task AddSkill_WithoutName_Invalid()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new SkillService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestSkill
            {
                Name = null
            };

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddSkill(request);
            });
        }

        [Fact]
        public async Task AddSkill_WithExistingName()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();

            var existingSkill = new Skill
            {
                Id = 1,
                Name = "Test"
            };

            mockSkillDao.Setup(d => d.GetSkillByName("Test"))
                            .ReturnsAsync(existingSkill);

            var service = new SkillService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestSkill
            {
                Name = "Test"
            };

            var exception = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddSkill(request);
            });
            Assert.Equal("The skill already exists!", exception.Message);

        }

        [Fact]
        public async Task DeleteSkill_CandidateHasIt()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new SkillService(mockSkillDao.Object, mockCandidateDao.Object);

            var skill = new Skill
            {
                Id = 1,
                Name = "C#"
            };

            var candidate = new Candidate
            {
                Id = 1,
                Name = "Test",
                Email = "test@gmail.com",
                ContactNumber = "123456",
                Skills = new List<Skill>
                {
                    skill
                }
            };

            mockSkillDao.Setup(d => d.GetSkillById(skill.Id))
                            .ReturnsAsync(skill);

            mockCandidateDao.Setup(d => d.GetCandidatesBySkill(skill.Name))
                            .ReturnsAsync(new List<Candidate> { candidate});

            var exception = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.DeleteSkill(skill.Id);
            });
            Assert.Equal("You can't delete skill. Some candidates have this skill.", exception.Message);

            mockSkillDao.Verify(d => d.DeleteSkill(It.IsAny<Skill>()), Times.Never());

        }
    }
}
