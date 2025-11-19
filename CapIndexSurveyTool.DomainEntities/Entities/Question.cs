using CapIndexSurveyTool.DomainEntities.Enums;
using System.Collections.Generic;

namespace CapIndexSurveyTool.DomainEntities.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public string Text { get; set; } = "";
        public QuestionType Type { get; set; }
        public int? ParentQuestionId { get; set; }
        public int? VisibilityAnswerId { get; set; }
        public List<AnswerOption> AnswerOptions { get; set; } = new();
    }
}