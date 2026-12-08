using FluentValidation;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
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

            RuleFor(x => x.IsResolved)
                .NotEmpty()
                .WithMessage("A response must be specified.");
        }
    }
}
