public interface ITodoService
{
    public Guid Id {get;}
   public List<string> getAll();
}

public class TodoService : ITodoService
{
    public Guid Id {get;} = Guid.NewGuid();
    public List<string> getAll() => new() {"Learn DI", "Learn middlewear"}; 
}