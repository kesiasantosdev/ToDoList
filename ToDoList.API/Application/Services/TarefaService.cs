using ToDoList.API.Application.DTOs;
using ToDoList.API.Domain.Interfaces;
using ToDoList.API.Domain.Models;

namespace ToDoList.API.Application.Services
{
    public class TarefaService
    {
        private readonly ITarefaRepository _tarefaRepository;

        public TarefaService(ITarefaRepository tarefaRepository)
        {
            _tarefaRepository = tarefaRepository;
        }

        public async Task<IEnumerable<TarefaResponseDto>> GetAllAsync()
        {
            var tarefas = await _tarefaRepository.GetAllAsync();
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

        public async Task<TarefaResponseDto> AddAsync(CreateUpdateTarefasDto novaTarefa)
        {
            var tarefa = new Tarefa
            {
                NomeDaTarefa = novaTarefa.NomeDaTarefa,
                InicioDaTarefa = novaTarefa.InicioDaTarefa,
                FimDaTarefa = novaTarefa.FimDaTarefa,
                Concluido = false,
                CriadoEm = DateTime.Now
            };
            await _tarefaRepository.AddAsync(tarefa);
            await _tarefaRepository.SaveChangesAsync();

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

        public async Task<TarefaResponseDto> AtualizarTarefa(int id, CreateUpdateTarefasDto tarefaAtualizada)
        {
            var tarefaExistente = await _tarefaRepository.GetByIdAsync(id);
            if (tarefaExistente == null)
            {
                return null;
            }
            tarefaExistente.NomeDaTarefa = tarefaAtualizada.NomeDaTarefa;
            tarefaExistente.InicioDaTarefa = tarefaAtualizada.InicioDaTarefa;
            tarefaExistente.FimDaTarefa = tarefaAtualizada.FimDaTarefa;
            tarefaExistente.Concluido = tarefaAtualizada.Concluido;
            _tarefaRepository.Update(tarefaExistente);
            await _tarefaRepository.SaveChangesAsync();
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

        public async Task<bool> DeletarTarefa(int id)
        {
            var tarefaParaDeletar = await _tarefaRepository.GetByIdAsync(id);
            if (tarefaParaDeletar == null)
            {
                return false;
            }
            _tarefaRepository.Delete(tarefaParaDeletar);
            await _tarefaRepository.SaveChangesAsync();
            var tarefaResponse = new TarefaResponseDto
            {
                Id = tarefaParaDeletar.Id,
                NomeDaTarefa = tarefaParaDeletar.NomeDaTarefa,
                InicioDaTarefa = tarefaParaDeletar.InicioDaTarefa,
                FimDaTarefa = tarefaParaDeletar.FimDaTarefa,
                Concluido = tarefaParaDeletar.Concluido,
                CriadoEm = tarefaParaDeletar.CriadoEm
            };
            return true;
        }
    }
}
