using FluentValidation;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
    /// <summary>
    /// Defines validation rules for responding to a ticket's resolution.
    /// </summary>
    public class RespondToResolutionCommandValidator : AbstractValidator<RespondToResolutionCommand>
    {
        public RespondToResolutionCommandValidator() 
        { 
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("A support agent must be specified.");

            RuleFor(x => x.TicketId)
                .NotEmpty()
                .WithMessage("A ticket must be specified.");
        }
    }
}
