using FluentValidation;

namespace Helpdesk.Api.Features.Tickets.ChangeTicketStatus
{
    /// <summary>
    /// Defines validation rules for changing a ticket status. 
    /// </summary>
    public class ChangeTicketStatusCommandValidator : AbstractValidator<ChangeTicketStatusCommand>
    {
        public ChangeTicketStatusCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("A user must be specified.");

            RuleFor(x => x.TicketId)
                .NotEmpty()
                .WithMessage("A ticket must be specified");

            RuleFor(x => x.NewStatus)
                .IsInEnum()
                .WithMessage("The provided new status is invalid.");
        }
    }
}
