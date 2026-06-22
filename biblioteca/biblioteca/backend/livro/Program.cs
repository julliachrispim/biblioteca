using Microsoft.EntityFrameworkCore;
using livro.Data;
using livro.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=receitas.db"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ─── CATEGORIAS ───
app.MapGet("/cadastrarlivros", async (AppDbContext db) =>
    await db.Categorias.ToListAsync());

app.MapGet("/cadastrarlivros/{id}", async (int id, AppDbContext db) =>
    await db.Categorias.FirstOrDefaultAsync(x => x.Id == id) is CadastrarLivros c
        ? Results.Ok(c) : Results.NotFound());

app.MapPost("/cadastrarlivros", async (CadastrarLivros cadastrarlivros, AppDbContext db) =>
{
    db.CadastrarLivros.Add(cadastrarlivros);
    await db.SaveChangesAsync();
    return Results.Created($"/cadastrarlivros/{cadastrarlivros.Id}", cadastrarlivros);
});

app.MapPut("/cadastrarlivros/{id}", async (int id, CadastrarLivros input, AppDbContext db) =>
{
    var cadastrarlivros = await db.CadastrarLivros.FirstOrDefaultAsync(x => x.Id == id);
    if (cadastrarlivros is null) return Results.NotFound();
    cadastrarlivros.Nome = input.Nome;
    cadastrarlivros.Descricao = input.Descricao;
    await db.SaveChangesAsync();
    return Results.Ok(cadastrarlivros);
});

app.MapDelete("/cadastrarlivros/{id}", async (int id, AppDbContext db) =>
{
    var cadastrarlivros = await db.cadastrarlivros.FirstOrDefaultAsync(x => x.Id == id);
    if (cadastrarlivros is null) return Results.NotFound();
    db.CadastrarLivros.Remove(cadastrarlivros);
    await db.SaveChangesAsync();
    return Results.NoContent();
});


app.MapGet("/Autor", async (AppDbContext db) =>
    await db.Autor.ToListAsync());

app.MapGet("/Autor/{id}", async (int id, AppDbContext db) =>
    await db.Ingredientes.FirstOrDefaultAsync(x => x.Id == id) is Autor i
        ? Results.Ok(i) : Results.NotFound());

app.MapPost("/Autor", async (Autor autor, AppDbContext db) =>
{
    db.Autor.Add(autor);
    await db.SaveChangesAsync();
    return Results.Created($"/autor/{autor.Id}", autor);
});

app.MapPut("/autor/{id}", async (int id, Autor input, AppDbContext db) =>
{
    var autor = await db.Autor.FirstOrDefaultAsync(x => x.Id == id);
    if (autor is null) return Results.NotFound();
    autor.Nome = input.Autor;
    autor.Genero = Autor.Genero;
    await db.SaveChangesAsync();
    return Results.Ok(autor);
});

app.MapDelete("/autor/{id}", async (int id, AppDbContext db) =>
{
    var autor = await db.Ingredientes.FirstOrDefaultAsync(x => x.Id == id);
    if (ingrediente is null) return Results.NotFound();
    db.Ingredientes.Remove(ingrediente);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ─── livrosdisponiveis ───
app.MapGet("/livrosdisponiveis", async (AppDbContext db) =>
    await db.LivrosDisponiveis
        .Include(r => r.CadastrarLivros)
        .Include(r => r.Autor)
        .ToListAsync());

app.MapGet("/livrosdisponiveis/{id}", async (int id, AppDbContext db) =>
    await db.Receitas
        .Include(r => r.CadastrarLivros)
        .Include(r => r.Autor)
        .FirstOrDefaultAsync(r => r.Id == id) is LivrosDisponiveis r
        ? Results.Ok(r) : Results.NotFound());

app.MapPost("/livrosdisponiveis", async (LivrosDisponiveis livrosdisponiveis, AppDbContext db) =>
{
    db.LivrosDisponiveis.Add(livrosdisponiveis);
    await db.SaveChangesAsync();
    return Results.Created($"/livrosdisponiveis/{livrosdisponiveis.Id}", receita);
});

app.MapPut("/livrosdisponiveis/{id}", async (int id, LivrosDisponiveis input, AppDbContext db) =>
{
    var livrosdisponiveis = await db.LivrosDisponiveis.FirstOrDefaultAsync(x => x.Id == id);
    if (livrosdisponiveis is null) return Results.NotFound();

    receita.Nome = input.Nome;
    receita.Gênero = input.Gênero;
    receita.Paginas = input.Paginas;
    receita.LivroId = input.LivroId;
    receita.AutorId = input.AutorId;

    await db.SaveChangesAsync();
    return Results.Ok(livrosdisponiveis);
});

app.MapDelete("/livrosdisponiveis/{id}", async (int id, AppDbContext db) =>
{
    var livrosdisponiveis = await db.LivrosDisponiveis.FirstOrDefaultAsync(x => x.Id == id);
    if (livrosdisponiveis is null) return Results.NotFound();

    db.Receitas.Remove(livrosdisponiveis);
    await db.SaveChangesAsync();


    return Results.NoContent();
});

app.Run();