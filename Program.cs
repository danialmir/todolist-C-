using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDb>(o => o.UseSqlite("Data Source= todos.db"));
builder.Services.AddScoped<ITodoServices , TodoServices>();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();


var app = builder.Build(); 
app.UseStatusCodePages();
app.UseExceptionHandler();
app.MapTodoEndpoints();


app.Run();
