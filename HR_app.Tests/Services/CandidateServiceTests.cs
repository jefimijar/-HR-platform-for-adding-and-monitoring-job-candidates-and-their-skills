using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Moq;
using HR_app.Dao.IDao;
using HR_app.Services;
using HR_app.RequestModels;
using HR_app.Models;

namespace HR_app.Tests.Services
{
    
    public class CandidateServiceTests
    {
        [Fact]
        public async Task AddCandidate_WithoutName_Invalid ()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService (mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = null,
                ContactNumber = "123456",
                Email = "test@test.com",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
        }

        [Fact]
        public async Task AddCandidate_WithoutEmail_Invalid()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "Test",
                ContactNumber = "123456",
                Email = null,
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
        }

        [Fact]
        public async Task AddCandidate_WithoutContactNumber_Invalid()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "Test",
                ContactNumber = null,
                Email = "test@test.com",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
        }

        [Fact]
        public async Task AddCandidate_WithInvalidEmail_Invalid()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "Test",
                ContactNumber = "123456",
                Email = "invalid email",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
        }

        [Fact]
        public async Task AddCandidate_WithInvalidContactNumber_Invalid()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "Test",
                ContactNumber = "000",
                Email = "test@test.com",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
        }

        [Fact]
        public async Task AddCandidate_WithExistingEmail ()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();

            var existingCandidate = new Candidate
            {
                Id = 1,
                Name = "Test",
                Email = "test@gmail.com",
                ContactNumber = "123456"
            };

            mockCandidateDao.Setup(d => d.GetCandidateByEmail(existingCandidate.Email))
                            .ReturnsAsync(existingCandidate);

            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "New",
                ContactNumber = "333333",
                Email = "test@gmail.com",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            var exception = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
            Assert.Equal("A candidate with this email already exists!", exception.Message);

        }

        [Fact]
        public async Task AddCandidate_WithExistingContactNumber()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();

            var existingCandidate = new Candidate
            {
                Id = 1,
                Name = "Test",
                Email = "test@gmail.com",
                ContactNumber = "123456"
            };

            mockCandidateDao.Setup(d => d.GetCandidateByContactNumber(existingCandidate.ContactNumber))
                            .ReturnsAsync(existingCandidate);

            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "New",
                ContactNumber = "123456",
                Email = "test1@gmail.com",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"}
                }
            };

            var exception = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddCandidate(request);
            });
            Assert.Equal("A candidate with this contact number already exists!", exception.Message);

        }

        [Fact]
        public async Task AddSkillToCandidate_WhichAlreadyHas()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var existingSkill = new Skill { Id = 1, Name = "C#" };

            var existingCandidate = new Candidate
            {
                Id = 1,
                Name = "Test",
                Email = "test@gmail.com",
                ContactNumber = "123456",
                Skills = new List<Skill>
                {
                    existingSkill
                }
            };
            mockCandidateDao.Setup(d => d.GetCandidateById(existingCandidate.Id))
                            .ReturnsAsync(existingCandidate);

            mockSkillDao.Setup(d => d.GetSkillByName(existingSkill.Name))
                        .ReturnsAsync(existingSkill);

            var newSkill = new RequestSkill { Name = "C#" };


            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.AddSkillToCandidate(existingCandidate.Id, existingSkill.Name);
            });

            //Assert.Equal("Candidate already has that skill!", exception.Message);
        }

        [Fact]
        public async Task RemoveSkillFromCandidate_WhichDoesNotHave()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);


            var candidate = new Candidate
            {
                Id = 1,
                Name = "Test",
                Email = "test@gmail.com",
                ContactNumber = "123456",
                Skills = new List<Skill>
                {
                    new Skill {Id = 1, Name = "C#"}
                }
            };
            mockCandidateDao.Setup(d => d.GetCandidateById(candidate.Id))
                            .ReturnsAsync(candidate);


            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.RemoveSkillFromCandidate(candidate.Id, "SQL");
            });

        }

        [Fact]
        public async Task AddCandidate_WithDuplicatedSkills()
        {
            var mockCandidateDao = new Mock<ICandidateDao>();
            var mockSkillDao = new Mock<ISkillDao>();
            var service = new CandidateService(mockSkillDao.Object, mockCandidateDao.Object);

            var request = new RequestCandidate
            {
                Name = "Test",
                Email = "test@gmail.com",
                ContactNumber = "123456",
                Skills = new List<RequestSkill>
                {
                    new RequestSkill {Name = "C#"},
                    new RequestSkill {Name = "C#"},
                    new RequestSkill {Name = "SQL"},
                }
            };

            mockSkillDao.Setup(d => d.AddSkill(It.IsAny<Skill>()))
                        .ReturnsAsync((Skill s) =>
                        {
                            s.Id = new Random().Next(1, 1000);
                            return s;
                        });

            mockCandidateDao.Setup(d => d.AddCandidate(It.IsAny<Candidate>()))
                            .ReturnsAsync((Candidate c) => c);

            var result = await service.AddCandidate(request);

            Assert.NotNull(result);
            Assert.Equal(2, result.NamesOfSkills.Count);
            Assert.Contains("C#", result.NamesOfSkills);
            Assert.Contains("SQL", result.NamesOfSkills);
        }
    }
}
