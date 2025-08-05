var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("/", () => "Hello World!");
app.MapGet("/saudacao/{nome}", (string nome) => $"Olá, {nome}! Seja bem vindo!");
app.MapGet("/data", () => DateTime.Now);

app.Run();
