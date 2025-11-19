using Microsoft.EntityFrameworkCore;
using CapIndexSurveyTool.Infrastructure.Data;
using CapIndexSurveyTool.Domain.DomainEntities;
using CapIndexSurveyTool.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SurveyDbContext>(opt => opt.UseInMemoryDatabase("SurveyDB"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SurveyDbContext>();
    Seeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/surveys", (SurveyDbContext db) =>
    db.Surveys.Include(s => s.Questions).ThenInclude(q => q.AnswerOptions).ToList()
);

app.MapGet("/api/surveys/{id}", (int id, SurveyDbContext db) =>
    db.Surveys.Include(s => s.Questions).ThenInclude(q => q.AnswerOptions)
    .FirstOrDefault(s => s.Id == id)
);

app.MapPost("/api/responses", (Response response, SurveyDbContext db) =>
{
    var survey = db.Surveys.Include(s => s.Questions).ThenInclude(q => q.AnswerOptions)
                           .FirstOrDefault(s => s.Id == response.SurveyId);
    if (survey == null)
        return Results.BadRequest("Survey not found.");

    foreach (var ans in response.Answers)
    {
        var q = survey.Questions.FirstOrDefault(q => q.Id == ans.QuestionId);
        if (q == null) continue;
        if (ans.AnswerOptionId.HasValue)
        {
            var opt = q.AnswerOptions.FirstOrDefault(o => o.Id == ans.AnswerOptionId);
            if (opt != null)
                ans.Weight = opt.Weight;
        }
    }

    response.TotalScore = ScoringService.CalculateScore(response);
    db.Responses.Add(response);
    db.SaveChanges();
    return Results.Ok(response);
});

app.Run();