using ToDoList.API.Data;
using ToDoList.API.DTOs;
using ToDoList.API.Models;

namespace ToDoList.API.Services
{
    public class TarefaService
    {
        private readonly AppDbContext _context;

        public TarefaService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<TarefaResponseDto> ObterTodasAsTarefas()
        {
            var tarefas = _context.Tarefas.ToList();
            var tarefaResponses = tarefas.Select(tarefa => new TarefaResponseDto
            {
                Id = tarefa.Id,
                NomeDaTarefa = tarefa.NomeDaTarefa,
                InicioDaTarefa = tarefa.InicioDaTarefa,
                FimDaTarefa = tarefa.FimDaTarefa,
                Concluido = tarefa.Concluido,
                CriadoEm = tarefa.CriadoEm
            });
            return tarefaResponses;
        }

        public TarefaResponseDto CriarTabela(CreateUpdateTarefasDto novaTarefa)
        {
            var tarefa = new Tarefa
            {
                NomeDaTarefa = novaTarefa.NomeDaTarefa,
                InicioDaTarefa = novaTarefa.InicioDaTarefa,
                FimDaTarefa = novaTarefa.FimDaTarefa,
                Concluido = false,
                CriadoEm = DateTime.Now
            };
            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();

            var tarefaResponse = new TarefaResponseDto
            {
                Id = tarefa.Id,
                NomeDaTarefa = tarefa.NomeDaTarefa,
                InicioDaTarefa = tarefa.InicioDaTarefa,
                FimDaTarefa = tarefa.FimDaTarefa,
                Concluido = tarefa.Concluido,
                CriadoEm = tarefa.CriadoEm
            };
            return tarefaResponse;
        }

        public TarefaResponseDto AtualizarTarefa(int id, CreateUpdateTarefasDto tarefaAtualizada)
        {
            var tarefaExistente = _context.Tarefas.Find(id);
            if (tarefaExistente == null)
            {
                throw new KeyNotFoundException("Tarefa não encontrada.");
            }
            tarefaExistente.NomeDaTarefa = tarefaAtualizada.NomeDaTarefa;
            tarefaExistente.InicioDaTarefa = tarefaAtualizada.InicioDaTarefa;
            tarefaExistente.FimDaTarefa = tarefaAtualizada.FimDaTarefa;
            tarefaExistente.Concluido = tarefaAtualizada.Concluido;
            _context.SaveChanges();
            var tarefaResponse = new TarefaResponseDto
            {
                Id = tarefaExistente.Id,
                NomeDaTarefa = tarefaExistente.NomeDaTarefa,
                InicioDaTarefa = tarefaExistente.InicioDaTarefa,
                FimDaTarefa = tarefaExistente.FimDaTarefa,
                Concluido = tarefaExistente.Concluido,
                CriadoEm = tarefaExistente.CriadoEm
            };
            return tarefaResponse;
        }

        public TarefaResponseDto DeletarTarefa(int id)
        {
            var tarefaParaDeletar = _context.Tarefas.Find(id);
            if (tarefaParaDeletar == null)
            {
                throw new KeyNotFoundException("Tarefa não encontrada.");
            }
            _context.Tarefas.Remove(tarefaParaDeletar);
            _context.SaveChanges();
            var tarefaResponse = new TarefaResponseDto
            {
                Id = tarefaParaDeletar.Id,
                NomeDaTarefa = tarefaParaDeletar.NomeDaTarefa,
                InicioDaTarefa = tarefaParaDeletar.InicioDaTarefa,
                FimDaTarefa = tarefaParaDeletar.FimDaTarefa,
                Concluido = tarefaParaDeletar.Concluido,
                CriadoEm = tarefaParaDeletar.CriadoEm
            };
            return tarefaResponse;
        }
    }
}
