using SenseScape.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Core services
builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddSingleton<TextPreprocessor>();
builder.Services.AddSingleton<EmbeddingService>();
builder.Services.AddSingleton<EmotionService>();
builder.Services.AddSingleton<StanceService>();
builder.Services.AddSingleton<NarrativeClusterer>();
builder.Services.AddSingleton<DriftAnalyzer>();
builder.Services.AddSingleton<ExplanationService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseCors(policy =>
{
    policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
});

app.MapControllers();

app.Run();
