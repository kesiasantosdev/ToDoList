using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using ToDoList.API.Domain.Interfaces;
using ToDoList.API.Domain.Models;
using ToDoList.API.Infrastructure.Data;

namespace ToDoList.API.Infrastructure.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly AppDbContext _context;
        public TarefaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tarefa> GetByIdAsync(int id)
        {
            return await _context.Tarefas.FindAsync(id);
        }
        public async Task<IEnumerable<Tarefa>> GetAllAsync()
        {
            return await _context.Tarefas.ToListAsync();
        }

        public async Task AddAsync(Tarefa tarefa)
        {
            await _context.Tarefas.AddAsync(tarefa);
        }
        
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Update(Tarefa tarefa)
        {
            _context.Tarefas.Update(tarefa);
        }
        public void Delete(Tarefa tarefa)
        {
            _context.Tarefas.Remove(tarefa);
        }
    }
}
