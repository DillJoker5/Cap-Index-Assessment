using CapIndexSurveyTool.DomainEntities.Entities;

namespace CapIndexSurveyTool.DomainEntities.Services
{
    public class VisibilityService
    {
        public static bool IsQuestionVisible(Question question, List<AnswerResponse> previousAnswers)
        {
            if (question.ParentQuestionId == null) return true;
            if (question.VisibilityAnswerId == null) return true;

            return previousAnswers.Any(answer => answer.AnswerOptionId == question.VisibilityAnswerId);
        }
    }
}