using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.API.Data;
using ToDoList.API.DTOs;
using ToDoList.API.Models;
using ToDoList.API.Services;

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
        public IActionResult CriarTarefa([FromBody] CreateUpdateTarefasDto novaTarefa)
        {
            var tarefaCriada = _tarefaService.CriarTabela(novaTarefa);
            return Ok(tarefaCriada);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAllTasks()
        {
            var tarefas = _tarefaService.ObterTodasAsTarefas();
            return Ok(tarefas);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarTarefa(int id, [FromBody] CreateUpdateTarefasDto atualizarTarefa)
        {
            var tarefaAtualizada = _tarefaService.AtualizarTarefa(id, atualizarTarefa);
            if (tarefaAtualizada == null)
            {
                return NotFound();
            }
            return Ok(tarefaAtualizada);

        }
        [HttpDelete("{id}")]
        public IActionResult DeletarLista(int id)
        {
            var deletarTarefa = _tarefaService.DeletarTarefa(id);
            return Ok(deletarTarefa);
        }
    }
}
