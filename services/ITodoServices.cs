using DTOs;

interface ITodoServices
{
   public Task<List<TodoRequestDto>> GetAllTodosAsync();
   public Task<TodoRequestDto?> GetTodoAysnc(int id);
   public Task<TodoRequestDto> CreateTodoAsync(TodoCreateDto sentTodo);
   public Task<bool> UpdateTodoAsync(int id , TodoUpdateDto updatedtodo);
   public Task<bool> DeleteTodoAsync(int id);

   public Task<bool> MarkOngoing(int id);
    
}