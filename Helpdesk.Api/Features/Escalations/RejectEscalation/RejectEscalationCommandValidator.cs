using FluentValidation;

namespace Helpdesk.Api.Features.Escalations.RejectEscalation
{
    /// <summary>
    /// Defines validation rules for rejecting a ticket escalation request.
    /// </summary>
    public class RejectEscalationCommandValidator : AbstractValidator<RejectEscalationCommand>
    {
        public RejectEscalationCommandValidator() 
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("The user accepting the escalation must be specified.");

            RuleFor(x => x.EscalationRequestId)
                .NotEmpty()
                .WithMessage("The escalation request must be specified.");

            RuleFor(x => x.ResponseReason)
                .MaximumLength(1000)
                .WithMessage("An escalation response reason cannot exceed 1000 characters.");
        }
    }
}
