using Usuario.Domain.Dto.Request;
using Usuario.Domain.Service;
using Usuario.Domain.Service.Interface;
using Usuario.Endpoints;
using Usuario.Infra.Data;
using FluentValidation;
using Stuo.SuperApp.Expenses.WebApi.Mapper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Repository>();
builder.Services.AddScoped<IUsuarioService,UsuarioService>();
builder.Services.AddScoped<IValidator<CadastrarUsuarioRequest>, CadastrarUsuarioRequestValidator>();
builder.Services.AddScoped<IValidator<AtualizarUsuarioRequest>, AtualizarUsuarioRequestValidator>();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ModelsProfile>();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:8080")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


app.UseSwagger();   
app.UseSwaggerUI();

app.UseCors("LocalPolicy");

app.UsuariosEndpointsMap();

app.Run();