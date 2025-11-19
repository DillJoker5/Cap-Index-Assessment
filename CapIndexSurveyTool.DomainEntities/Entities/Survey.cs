using System.Collections.Generic;

namespace CapIndexSurveyTool.DomainEntities.Entities
{
    public class Survey
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public List<Question> Questions { get; set; } = new();
    }
}