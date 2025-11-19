using Microsoft.EntityFrameworkCore;
using CapIndexSurveyTool.DomainEntities.Entities;

namespace CapIndexSurveyTool.Infrastructure.Data
{
    public class SurveyDbContext : DbContext
    {
        public DbSet<Survey> Surveys => Set<Survey>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
        public DbSet<Response> Responses => Set<Response>();
        public DbSet<AnswerResponse> ResponseAnswers => Set<AnswerResponse>();
    }
}