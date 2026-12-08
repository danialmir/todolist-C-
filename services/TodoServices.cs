using Microsoft.EntityFrameworkCore;
using DTOs;


public class TodoServices : ITodoServices
{
    private readonly TodoDb _db;

    public TodoServices(TodoDb db)
    {
        _db = db;
    }

    public async Task<List<TodoRequestDto>> GetAllTodosAsync()
    {
        return await _db.Todos.Select(t => new TodoRequestDto(t.Id,t.Title,t.Isdone,t.States)).ToListAsync();        
    }

    public async Task<TodoRequestDto?> GetTodoAysnc(int id)
    {
        var todo = await  _db.Todos.FindAsync(id);
        return todo is null ? null : new TodoRequestDto(todo.Id,todo.Title,todo.Isdone,todo.States);
    }
    public async Task<TodoRequestDto> CreateTodoAsync(TodoCreateDto sentTodo)
    {
        var todo = new Todo
        {
            Title= sentTodo.Title
        };
        _db.Todos.Add(todo);
        await _db.SaveChangesAsync();
        return new TodoRequestDto(todo.Id,todo.Title,todo.Isdone,todo.States);

    }
    public async Task<bool> UpdateTodoAsync(int id,TodoUpdateDto updatedTodo)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null) return false;

        todo.Title =  updatedTodo.Title;
        todo.Isdone =  updatedTodo.IsDone;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        
        if (todo is null) return false;

        _db.Todos.Remove(todo);
        await _db.SaveChangesAsync();
        return true;
    }
    public async Task<bool> MarkOngoing(int id)
    {
        var todo =await  _db.Todos.FindAsync(id);
        if(todo is null) return false;
        todo.States = TodoStates.Ongoing;
        await _db.SaveChangesAsync();
        return true;


    }
    
}