using ToDoList.API.Domain.Models;

namespace ToDoList.API.Domain.Interfaces
{
    public interface ITarefaRepository
    {
        Task<IEnumerable<Tarefa>> GetAllAsync();
        Task<Tarefa> GetByIdAsync(int id);
        Task AddAsync(Tarefa tarefa);
        Task<int> SaveChangesAsync();
        void Update(Tarefa tarefa);
        void Delete(Tarefa tarefa);

    }
}
