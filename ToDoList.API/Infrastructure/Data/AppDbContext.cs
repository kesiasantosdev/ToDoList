using Microsoft.EntityFrameworkCore;
using ToDoList.API.Domain.Entities;
using ToDoList.API.Domain.Models;

namespace ToDoList.API.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
     
}
