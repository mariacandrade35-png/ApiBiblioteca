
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


// POST - Cadastrar um livro
app.MapPost("/livros", (LivroDados dados) =>
{
    var livro = new Livro(proximoId++, dados.Título, dados.Autor);
    livros.Add(livro);
    return Results.Created($"/livros/{livro.Id}", livro);
});


//PUT - Atualizar um livro
app.MapPut("/livros/{id}", (int id, LivroDados dados) =>
{
    var indice = livros.FindIndex(l => l.Id == id);
    if (indice == -1) return Results.NotFound();
    livros[indice] = new Livro(id, dados.Título, dados.Autor);
    return Results.Ok(livros[indice]);
});


//DELETE - excluir um livro
app.MapDelete("/livros/{id}", (int id) =>
{
    var livro = livros.FirstOrDefault(l => l.Id == id);
    if (livro is null) return Results.NotFound();
    livros.Remove(livro);
    return Results.NoContent();
});




app.Run();

record Livro(int Id, string Título, string Autor);
record LivroDados(string Título, string Autor);
