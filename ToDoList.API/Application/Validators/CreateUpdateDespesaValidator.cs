using FluentValidation;
using ToDoList.API.Application.DTOs;

namespace ToDoList.API.Application.Validators
{
    public class CreateUpdateDespesaValidator : AbstractValidator<CreateUpdateTarefasDto>
    {
        public CreateUpdateDespesaValidator()
        {
            RuleFor(x => x.NomeDaTarefa)
                .NotEmpty().WithMessage("O nome da tarefa é obrigatório.")
                .MaximumLength(100).WithMessage("O nome da tarefa não pode exceder 100 caracteres.");
            RuleFor(x => x.InicioDaTarefa)
                .NotEmpty().WithMessage("A data de início da tarefa é obrigatória.")
                .LessThanOrEqualTo(x => x.FimDaTarefa).WithMessage("A data de início deve ser anterior ou igual à data de fim.");
            RuleFor(x => x.FimDaTarefa)
                .NotEmpty().WithMessage("A data de fim da tarefa é obrigatória.")
                .GreaterThanOrEqualTo(x => x.InicioDaTarefa).WithMessage("A data de fim deve ser posterior ou igual à data de início.");
            RuleFor(x => x.Concluido)
                .NotNull().WithMessage("O status de conclusão da tarefa é obrigatório.");
        }

    }
}
