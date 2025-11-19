using CapIndexSurveyTool.DomainEntities.Entities;

namespace CapIndexSurveyTool.DomainEntities.Services
{
    public static class ScoringService
    {
        public static int CalculateScore(Response resp)
        {
            return resp.Answers.Sum(answer => answer.Weight);
        }
    }
}