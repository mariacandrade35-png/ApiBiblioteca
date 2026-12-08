
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Lista de livros em memória
var livros = new List<Livro>
{
    new(1, "Dom Casmurro", "Machado de Assis"),
    new(2, "O cortiço", "Aluísio Azevedo")
};

var proximoId = 3;

// GET - listar todos os livros
app.MapGet("/livros", () => Results.Ok(livros));

// GET - buscar livro por ID
app.MapGet("/livros/{id}", (int id) =>
{
    var livro = livros.FirstOrDefault(l => l.Id == id);

    if (livro is null)
        return Results.NotFound();

    return Results.Ok(livro);
});



app.Run();

record Livro(int Id, string Título, string Autor);
record LivroDados(string Título, string Autor);
