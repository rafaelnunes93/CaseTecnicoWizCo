using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WizCo.Application.Pedidos.Models.Request;

namespace WizCo.Application.Validators
{
    public class CreateItemPedidoRequestValidator : AbstractValidator<CreateItemPedidoRequest>
    {
        public CreateItemPedidoRequestValidator()
        {
            RuleFor(x => x.ProdutoNome)
                .NotEmpty().WithMessage("Nome do produto é obrigatório.")
                .MaximumLength(200).WithMessage("Nome do produto deve ter no máximo 200 caracteres.");

            RuleFor(x => x.Quantidade)
                .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");

            RuleFor(x => x.PrecoUnitario)
                .GreaterThan(0).WithMessage("Preço unitário deve ser maior que zero.");
        }
    }
}
