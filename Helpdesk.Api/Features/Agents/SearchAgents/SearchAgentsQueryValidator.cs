using FluentValidation;

namespace Helpdesk.Api.Features.Agents.SearchAgents
{
    /// <summary>
    /// Defines validation rules for searching for support agents. 
    /// </summary>
    public class SearchAgentsQueryValidator : AbstractValidator<SearchAgentsQuery>
    {
        public SearchAgentsQueryValidator() 
        {
            RuleFor(x => x.SearchTerm)
                .MaximumLength(256)
                .WithMessage("The search term may not contain more than 256 characters.");
        }
    }
}
