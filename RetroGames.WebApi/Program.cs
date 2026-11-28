using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Middlewares;

// Lê o arquivo .env (procurando também nas pastas acima, até a raiz do repositório) e
// coloca cada linha nas variáveis de ambiente. Precisa vir antes do CreateBuilder,
// que lê as variáveis de ambiente quando monta a configuração.
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// A linha ConnectionStrings__Default do .env vira ConnectionStrings:Default na configuração.
// Sem ela, a API para já na subida, com uma mensagem clara (e sem mostrar senha).
var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string não encontrada. Crie o arquivo .env na raiz do repositório, " +
        "a partir do .env.example, com a linha ConnectionStrings__Default.");
}

// 1. Serviços (injeção de dependência)
builder.Services.AddRepositorios(connectionString);
builder.Services.AddServicosDeNegocio();
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

// 2. Pipeline HTTP: a requisição passa por cada etapa, na ordem em que aparecem.
app.UseExceptionHandler(); // primeira etapa: pega a exceção de qualquer etapa seguinte

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // descrição da API em /openapi/v1.json
    app.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames API")); // página /swagger
}

app.MapControllers(); // entrega a requisição ao controller da rota

app.Run();
