public static class TodoEndPoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todo");

        group.MapGet("/",async (ITodoServices todoServices)=>
        Results.Ok(await todoServices.GetAllTodosAsync())
        );

        group.MapGet("/{id}", async (int id, ITodoServices todoServices)=> await todoServices.GetTodoAysnc(id));

        group.MapPost("/", async (ITodoServices todoServices,TodoCreateDto input) =>
        {
            var created = await todoServices.CreateTodoAsync(input);
            return Results.Created($"/todos/{created.Id}", created);
        });
        group.MapPut("/{id}", async (int id , TodoUpdateDto input , ITodoServices todoServices) => await todoServices.UpdateTodoAsync(id,input) ? Results.NoContent(): Results.NotFound());
        group.MapDelete("/{id}", async (int id,ITodoServices todoServices)=> await todoServices.DeleteTodoAsync(id) ? Results.NoContent() : Results.NotFound());        
    }
    
}