using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class TodoDb : IdentityDbContext<IdentityUser>
{
    public TodoDb (DbContextOptions<TodoDb> options) : base(options) {}
    public DbSet<Todo> Todos => Set<Todo>();
}
