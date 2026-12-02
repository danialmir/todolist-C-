using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDb>(o => o.UseSqlite("Data Source= todos.db"));
builder.Services.AddValidation();

var app = builder.Build(); 

app.MapGet("/todo", async (TodoDb db)=> await db.Todos.Select((Todo t)=>new TodoRequestDto(t.Id,t.Title,t.Isdone)).ToListAsync());

app.MapGet("/todo/{id}", async (int id , TodoDb db) => await db.Todos.FindAsync(id) is Todo todo ? Results.Ok(new TodoRequestDto(todo.Id,todo.Title,todo.Isdone)): Results.NotFound());

app.MapPost("/todo",async (TodoCreateDto todoDto , TodoDb db) =>
{
    var todo = new Todo {Title = todoDto.Title};
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todo/{todo.Id}",new TodoRequestDto(todo.Id , todo.Title,todo.Isdone));
} );

app.MapPut("/todo/{id}",async (int id , TodoUpdateDto input,TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if(todo is null) return Results.NotFound();

    todo.Title = input.Title;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/todo/{id}", async (int id, TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();
    db.Todos.Remove(todo);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
