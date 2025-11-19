using Xunit;
using CapIndexSurveyTool.Domain.DomainEntities;
using CapIndexSurveyTool.Domain.Services;

namespace CapIndexSurveyTool.APITests
{
    public class ResponseValidationTests
    {
        [Fact]
        public void ResponseValidationsTests_IsQuestionVisible_ReturnTrueWhenParentsMatchAnswer()
        {
            // Arrange
            var question = new Question { ParentQuestion = 1, VisibilityAnswerId = 2 };
            var answers = new List<AnswerResponse> { new() { AnswerOptionsId = 2 } };

            // Act
            var questionVisible = VisibilityService.IsQuestionVisible(question, answers);

            // Assert
            Assert.True(questionVisible);
        }

        [Fact]
        public void ResponseValidationTests_IsQuestionVisible_ReturnFalseWhenParentsDontMatchAnswer()
        {
            // Arrange
            var question = new Question { ParentQuestionId = 1, VisibilityAnswerId = 3 };
            var answers = new List<AnswerResponse> { new() { AnswerOptionId = 2 } };

            // Act
            var questionVisible = VisibilityService.IsQuestionVisible(question, answers);

            // Assert
            Assert.False(questionVisible);
        }
    }
}