namespace Services;

using Microsoft.EntityFrameworkCore;
using DTOs;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

public class TodoServices : ITodoServices
{
    private readonly TodoDb _db;
    private readonly ClaimsPrincipal _claims;

    public TodoServices(TodoDb db)
    {
        _db = db;
    }

    public async Task<List<TodoRequestDto>> GetAllTodosAsync(string userId)
    {
        return await _db.Todos.Where(t => t.UserId == userId).Select(t => new TodoRequestDto(t.Id,t.Title,t.Isdone,t.States)).ToListAsync();        
    }

    public async Task<TodoRequestDto?> GetTodoAysnc(int id,string userId)
    {
        var todo = await  _db.Todos.FirstOrDefaultAsync((todo)=> todo.Id == id && todo.UserId == userId);
        return todo is null ? null : new TodoRequestDto(todo.Id,todo.Title,todo.Isdone,todo.States);
    }
    public async Task<TodoRequestDto> CreateTodoAsync(TodoCreateDto sentTodo,string userId)
    {
        var todo = new Todo
        {
            UserId = userId,
            Title= sentTodo.Title
        };
        _db.Todos.Add(todo);
        await _db.SaveChangesAsync();
        return new TodoRequestDto(todo.Id,todo.Title,todo.Isdone,todo.States);

    }
    public async Task<bool> UpdateTodoAsync(int id,string userId,TodoUpdateDto updatedTodo)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null) return false;
        if (todo.UserId != userId) return false;

        todo.Title =  updatedTodo.Title;
        todo.Isdone =  updatedTodo.IsDone;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTodoAsync(int id,string userId)
    {
        var todo = await _db.Todos.FindAsync(id);
        
        if (todo is null) return false;
        if (todo.UserId != userId) return false;

        _db.Todos.Remove(todo);
        await _db.SaveChangesAsync();
        return true;
    }
    public async Task<bool> MarkOngoing(int id,string userId)
    {
        var todo =await  _db.Todos.FindAsync(id);
        if(todo.UserId != userId) return false;
        if(todo is null) return false;
        todo.States = TodoStates.Ongoing;
        await _db.SaveChangesAsync();
        return true;


    }

    
}