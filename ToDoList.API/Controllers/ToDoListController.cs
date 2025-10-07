using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoList.API.Data;
using ToDoList.API.Models;

namespace ToDoList.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoListController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ToDoListController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CriarTarefa([FromBody] Tarefa novaTarefa)
        {
            novaTarefa.CriadoEm = DateTime.Now;
            _context.Tarefas.Add(novaTarefa);
            _context.SaveChanges();
            return Ok(novaTarefa);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAllTasks()
        {
            var tarefas = _context.Tarefas.ToList();
            return Ok(tarefas);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarTarefa(int id, [FromBody] Tarefa tarefa)
        {
            _context.Tarefas.Update(tarefa);
            _context.SaveChanges();
            return Ok(tarefa);

        }
    }
}
