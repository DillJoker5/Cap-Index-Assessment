using CapIndexSurveyTool.DomainEntities.Entities;
using CapIndexSurveyTool.DomainEntities.Enums;

namespace CapIndexSurveyTool.Infrastructure.Data
{
    public static class Seeder
    {
        public static void Seed(SurveyDbContext dbContext)
        {
            // Return early if there are any current Surveys
            if (dbContext.Surveys.Any()) return;

            // Seed data for Surveys
            var survey = new Survey
            {
                Id = 1,
                Title = "Employee Feedback",
                Description = "Employee satisfaction survey.",
                Questions = new List<Question>
                {
                    new Question
                    {
                        Id = 1,
                        Text = "Do you have a job that you enjoy?",
                        Type = QuestionType.SingleChoice,
                        AnswerOptions = new List<AnswerOption>
                        {
                            new() { Id = 1, Text = "Yes", Weight = 10 },
                            new() { Id = 2, Text = "No", Weight = 0 }
                        }
                    },
                    new Question
                    {
                        Id = 2,
                        Text = "What can be improved?",
                        Type = QuestionType.FreeText,
                        ParentQuestionId = 1,
                        VisibilityAnswerId = 2
                    }
                }
            };

            dbContext.Surveys.Add(survey);
            dbContext.SaveChanges();
        }
    }
}