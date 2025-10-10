using System;
using System.Data;

namespace ToDoList.API.Domain.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string NomeDaTarefa { get; set; } = string.Empty;
        public DateTime InicioDaTarefa { get; set; }
        public DateTime FimDaTarefa { get; set; }
        public bool Concluido { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
