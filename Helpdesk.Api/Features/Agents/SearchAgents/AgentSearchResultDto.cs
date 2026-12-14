namespace Helpdesk.Api.Features.Agents.SearchAgents
{
    /// <summary>
    /// Represents a single agent basic information. 
    /// </summary>
    /// <param name="AgentId">The unique identifier of the support agent.</param>
    /// <param name="AgentDisplayName">The display name of the support agent.</param>
    /// <param name="AgentEmail">The email address of the support agent.</param>
    /// <param name="AgentImageUrl">The image url of the support agent.</param>
    public record AgentSearchResultDto(Guid AgentId, string AgentDisplayName, string AgentEmail, string? AgentImageUrl);
}
