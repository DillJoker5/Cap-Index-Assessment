using System;
using System.Collections.Generic;

namespace CapIndexSurveyTool.DomainEntities.Entities
{
    public class Response
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public int TotalScore { get; set; }
        public List<AnswerResponse> Answers { get; set; } = new();
    }
}