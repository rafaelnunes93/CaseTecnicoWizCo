using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WizCo.Application.Pedidos.Models.Request;

namespace WizCo.Application.Validators
{
    public class CreatePedidoRequestValidator : AbstractValidator<CreatePedidoRequest>
    {
        public CreatePedidoRequestValidator()
        {
            RuleFor(x => x.ClienteNome)
                .NotEmpty().WithMessage("Nome do cliente é obrigatório.")
                .MaximumLength(150).WithMessage("Nome do cliente deve ter no máximo 150 caracteres.");

            RuleFor(x => x.Itens)
                .NotEmpty().WithMessage("O pedido deve conter ao menos um item.");

            RuleForEach(x => x.Itens).SetValidator(new CreateItemPedidoRequestValidator());
        }
    }
}