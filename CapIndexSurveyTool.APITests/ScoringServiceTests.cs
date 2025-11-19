using Xunit;
using CapIndexSurveyTool.Domain.DomainEntities;
using CapIndexSurveyTool.Domain.Services;

namespace CapIndexSurveyTool.APITests
{
    public class ScoringServiceTests
    {
        [Fact]
        public void ScoringService_CalculateScore_SumWeightsCorrectly()
        {
            // Arrange
            var response = new Response
            {
                Answers = new List<AnswerResponse>
                {
                    new() { Weight = 5 },
                    new() { Weight = 10}
                }
            };

            // Act
            var result = ScoringService.CalculateScore(response);

            // Assert
            Assert.IsEqual(15, result);
        }
    }
}