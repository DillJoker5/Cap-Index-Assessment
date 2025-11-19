namespace CapIndexSurveyTool.DomainEntities.Entities
{
    public class AnswerResponse
    {
        public int Id { get; set; }
        public int ResponseId { get; set; }
        public int QuestionId { get; set; }
        public int? AnswerOptionId { get; set; }
        public string? FreeText { get; set; }
        public int Weight { get; set; }
    }
}