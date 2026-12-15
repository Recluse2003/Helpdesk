using FluentValidation;

namespace Helpdesk.Api.Features.Escalations.WithdrawEscalation
{
    /// <summary>
    /// Defines validation rules for withdrawing a waiting escalation request.
    /// </summary>
    public class WithdrawEscalationCommandValidator : AbstractValidator<WithdrawEscalationCommand>
    {
        public WithdrawEscalationCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("The user requesting to withdraw the waiting escalation request must be specified.");

            RuleFor(x => x.EscalationRequestId)
                .NotEmpty()
                .WithMessage("The waiting escalation request being withdrawn must be specified.");
        }
    }
}
