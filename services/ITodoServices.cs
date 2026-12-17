namespace Services;

using DTOs;

interface ITodoServices
{
   public Task<List<TodoRequestDto>> GetAllTodosAsync(string userId);
   public Task<TodoRequestDto?> GetTodoAysnc(int id,string userId);
   public Task<TodoRequestDto> CreateTodoAsync(TodoCreateDto sentTodo,string userId);
   public Task<bool> UpdateTodoAsync(int id ,string userId, TodoUpdateDto updatedtodo);
   public Task<bool> DeleteTodoAsync(int id,string userId);

   public Task<bool> MarkOngoing(int id,string userId);
    
}