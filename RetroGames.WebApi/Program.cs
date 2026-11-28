using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services.Interfaces;
using RetroGames.WebApi.ActionFilters;
using RetroGames.WebApi.ApiModels;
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
builder.Services.AddControllers(opcoes => opcoes.Filters.Add<FluentValidationFilter>())
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        // Quando o dado nem chega a virar objeto (JSON malformado, "abc" onde se espera número),
        // o [ApiController] recusa antes do validator. A resposta segue o envelope, sem lista de campos.
        opcoes.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(new RetroGamesResponseApiModel(
            ResponseCodes.MODEL_STATE_INVALIDO.Code, ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage));
    });
builder.Services.AddValidatorsFromAssemblyContaining<Program>(); // registra todo AbstractValidator do projeto
builder.Services.AddAutenticacao();
builder.Services.AddAutorizacao();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

// Administrador inicial: e-mail e senha vêm do .env (AdminInicial__Email e AdminInicial__Senha).
// Se ainda não existe nenhum administrador, ele é criado agora, com a senha em hash.
var emailAdmin = builder.Configuration["AdminInicial:Email"];
var senhaAdmin = builder.Configuration["AdminInicial:Senha"];
if (string.IsNullOrWhiteSpace(emailAdmin) || string.IsNullOrWhiteSpace(senhaAdmin))
{
    throw new InvalidOperationException(
        "Administrador inicial não configurado. Acrescente AdminInicial__Email e AdminInicial__Senha ao .env.");
}
using (var escopo = app.Services.CreateScope())
{
    var autenticacaoService = escopo.ServiceProvider.GetRequiredService<IAutenticacaoService>();
    await autenticacaoService.GarantirAdministradorInicialAsync(emailAdmin, senhaAdmin);
}

// 2. Pipeline HTTP: a requisição passa por cada etapa, na ordem em que aparecem.
app.UseExceptionHandler(); // primeira etapa: pega a exceção de qualquer etapa seguinte

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous(); // descrição da API em /openapi/v1.json, liberada sem login
    app.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames API")); // página /swagger
}

app.UseAuthentication(); // lê o cookie: quem é você?
app.UseAuthorization();  // aplica [Authorize]: você pode?

app.MapControllers(); // entrega a requisição ao controller da rota

await app.RunAsync();
