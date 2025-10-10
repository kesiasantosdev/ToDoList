namespace ToDoList.API.DTOs
{
    public class CreateUpdateTarefasDto
    {
        public string NomeDaTarefa { get; set; } = string.Empty;
        public DateTime InicioDaTarefa { get; set; }
        public DateTime FimDaTarefa { get; set; }
        public bool Concluido { get; internal set; }
    }
}
