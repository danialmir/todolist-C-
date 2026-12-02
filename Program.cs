var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ITodoService,TodoService>();
var app = builder.Build();



app.MapGet("/todo" , (ITodoService service, ITodoService service1)=> new {a =service.Id , b = service1.Id});
app.Use(async (context, next) =>
{
   Console.WriteLine("hello");
   await next();
   Console.WriteLine("goodbye"); 
});
app.Use(async (context,next)=>
{
    Console.WriteLine($"requsest {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"Response: {context.Response.StatusCode}");
}
);
app.Run();
