using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DTOs;
using Services;
public static class TodoEndPoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todo").RequireAuthorization();

        group.MapGet("/",async (ITodoServices todoServices,ClaimsPrincipal user) =>
        {
        var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Results.Ok(await todoServices.GetAllTodosAsync(userId));
        }
        );

        group.MapGet("/{id}", async (int id, ITodoServices todoServices,ClaimsPrincipal user)=>
        {
         var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
         var todo = await todoServices.GetTodoAysnc(id,userId);
         return todo is null ? Results.Problem(title: "Todo Not Found" ,statusCode: StatusCodes.Status404NotFound, detail:"todo with the given id is not found"): Results.Ok(todo); 
        });

        group.MapPost("/", async (ITodoServices todoServices,ClaimsPrincipal user,TodoCreateDto input) =>
        {
            var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var created = await todoServices.CreateTodoAsync(input,userId);
            return Results.Created($"/todos/{created.Id}", created);
        });
        group.MapPut("/{id}", async (int id , TodoUpdateDto input , ITodoServices todoServices,ClaimsPrincipal user) =>
        {
        var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub); 
        return await todoServices.UpdateTodoAsync(id,userId,input) ? Results.NoContent(): Results.Problem(title: "Not found" , detail: "the todo with the given id is not found", statusCode: StatusCodes.Status404NotFound);
        });
        group.MapDelete("/{id}", async (int id,ITodoServices todoServices,ClaimsPrincipal user)=> 
     {
        var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub);        
        return await todoServices.DeleteTodoAsync(id,userId) ? Results.NoContent() : Results.Problem(title: "Not found" , detail: "the todo with the given id is not found", statusCode: StatusCodes.Status404NotFound);
    });       
        group.MapPut("/markOngoing/{id}",async (int id , ITodoServices services,ClaimsPrincipal user) =>
        {
            var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub);            
            return await services.MarkOngoing(id,userId) ? Results.NoContent() :Results.Problem(title: "Not found" , detail: "the todo with the given id is not found", statusCode: StatusCodes.Status404NotFound) ;
        });
    }
    
}