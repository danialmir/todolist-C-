using DTOs;

public static class TodoEndPoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todo");

        group.MapGet("/",async (ITodoServices todoServices)=>
        Results.Ok(await todoServices.GetAllTodosAsync())
        );

        group.MapGet("/{id}", async (int id, ITodoServices todoServices)=>
        {
         var todo = await todoServices.GetTodoAysnc(id);
         return todo is null ? Results.Problem(title: "Todo Not Found" ,statusCode: StatusCodes.Status404NotFound, detail:"todo with the given id is not found"): Results.Ok(todo); 
        });

        group.MapPost("/", async (ITodoServices todoServices,TodoCreateDto input) =>
        {
            var created = await todoServices.CreateTodoAsync(input);
            return Results.Created($"/todos/{created.Id}", created);
        });
        group.MapPut("/{id}", async (int id , TodoUpdateDto input , ITodoServices todoServices) => await todoServices.UpdateTodoAsync(id,input) ? Results.NoContent(): Results.Problem(title: "Not found" , detail: "the todo with the given id is not found", statusCode: StatusCodes.Status404NotFound));
        group.MapDelete("/{id}", async (int id,ITodoServices todoServices)=> await todoServices.DeleteTodoAsync(id) ? Results.NoContent() : Results.Problem(title: "Not found" , detail: "the todo with the given id is not found", statusCode: StatusCodes.Status404NotFound));        
        group.MapPut("/markOngoing/{id}",async (int id , ITodoServices services) =>
        {
            return await services.MarkOngoing(id) ? Results.NoContent() :Results.Problem(title: "Not found" , detail: "the todo with the given id is not found", statusCode: StatusCodes.Status404NotFound) ;
        });
    }
    
}