using Microsoft.AspNetCore.Mvc;
using ToDoList.API.Application.DTOs;
using ToDoList.API.Application.Services;

namespace ToDoList.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoListController : ControllerBase
    {
        private readonly TarefaService _tarefaService;
        public ToDoListController(TarefaService service)
        {
           _tarefaService = service;
        }

        [HttpPost]
        public async Task<IActionResult> CriarTarefa([FromBody] CreateUpdateTarefasDto novaTarefa)
        {
            var tarefaCriada = await _tarefaService.AddAsync(novaTarefa);
            return Ok(tarefaCriada);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllTasks()
        {
            var tarefas = await _tarefaService.GetAllAsync();
            return Ok(tarefas);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarTarefa(int id, [FromBody] CreateUpdateTarefasDto atualizarTarefa)
        {
            var tarefaAtualizada = await _tarefaService.AtualizarTarefa(id, atualizarTarefa);
            if (tarefaAtualizada == null)
            {
                return NotFound();
            }
            return Ok(tarefaAtualizada);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarLista(int id)
        {
            var deletarTarefa = await _tarefaService.DeletarTarefa(id);
            return Ok(deletarTarefa);
        }
    }
}
