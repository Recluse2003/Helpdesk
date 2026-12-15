using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using Helpdesk.Api.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;

namespace Helpdesk.Tests.Integration.Features.Escalations
{
    public class WithdrawEscalationEndpointTests : IntegrationTestBase
    {
        public WithdrawEscalationEndpointTests(CustomWebApplicationFactory factory)
            : base(factory)
        {
        }

        private async Task<ApplicationUser> CreateUserAsync(string displayName, string role)
        {
            using var scope = Factory.Services.CreateScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var user = new ApplicationUser
            {
                UserName = $"user-{Guid.NewGuid()}@example.com",
                Email = $"user-{Guid.NewGuid()}@example.com",
                DisplayName = displayName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, "Password123!");

            var roleResult = await userManager.AddToRoleAsync(user, role);

            return user;
        }

        private async Task<string> GenerateAccessTokenAsync(ApplicationUser user)
        {
            using var scope = Factory.Services.CreateScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();

            var roles = await userManager.GetRolesAsync(user);

            return tokenService.GenerateAccessToken(
                user.Id,
                user.Email!,
                user.DisplayName,
                roles);
        }

        private async Task<Ticket> CreateAssignedTicketAsync(Guid agentId)
        {
            using var scope = Factory.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<HelpdeskDbContext>();

            var creator = await context.Users.FirstAsync(x => x.Id == agentId);

            var ticketResult = Ticket.Create(
                "Test ticket",
                "A test ticket description.",
                creator.Id);

            var ticket = ticketResult.Value;

            ticket.Claim(agentId);

            context.Tickets.Add(ticket);

            await context.SaveChangesAsync();

            return ticket;
        }

        private async Task<EscalationRequest> CreateActiveEscalationRequest(
            Guid ticketId,
            Guid requestedByUserId,
            Guid? proposedRecipientUserId = null)
        {
            using var scope = Factory.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<HelpdeskDbContext>();

            var ticket = await context.Tickets.FirstAsync(x => x.Id == ticketId);

            ticket!.RequestEscalation(
                "Escalation Reason.",
                requestedByUserId,
                proposedRecipientUserId == null ? null : proposedRecipientUserId);

            context.EscalationRequests.Add(ticket.EscalationRequests.First());
            await context.SaveChangesAsync();

            return ticket.EscalationRequests.First();
        }

        private void Authenticate(string token)
        {
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task WithdrawEscalation_WhenUserIsUnauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            Client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await Client.PostAsync(
                $"/api/escalations/{Guid.NewGuid()}/withdraw",
                null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Theory]
        [InlineData(RoleNames.Customer)]
        [InlineData(RoleNames.Administrator)]
        public async Task WithdrawEscalation_WhenUserDoesNotHaveSupportAgentRole_ReturnsForbidden(string role)
        {
            // Arrange
            var user = await CreateUserAsync("Test User", role);

            var token = await GenerateAccessTokenAsync(user);
            Authenticate(token);

            // Act
            var response = await Client.PostAsync(
                $"/api/escalations/{Guid.NewGuid()}/withdraw",
                null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task WithdrawEscalation_WhenRequestDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var agent = await CreateUserAsync("Test Agent", RoleNames.SupportAgent);

            var token = await GenerateAccessTokenAsync(agent);
            Authenticate(token);

            // Act
            var response = await Client.PostAsync(
                $"/api/escalations/{Guid.NewGuid()}/withdraw",
                null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task WithdrawEscalation_WhenUserIsNotRequestAuthor_ReturnsForbidden()
        {
            // Arrange
            var requestingAgent = await CreateUserAsync("Requesting Agent", RoleNames.SupportAgent);
            var otherAgent = await CreateUserAsync("Other Agent", RoleNames.SupportAgent);

            var ticket = await CreateAssignedTicketAsync(requestingAgent.Id);

            var escalation = await CreateActiveEscalationRequest(
                ticket.Id,
                requestingAgent.Id);

            var token = await GenerateAccessTokenAsync(otherAgent);
            Authenticate(token);

            // Act
            var response = await Client.PostAsync(
                $"/api/escalations/{escalation.Id}/withdraw",
                null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task WithdrawEscalation_WhenRequestAlreadyWithdrawn_ReturnsConflict()
        {
            // Arrange
            var agent = await CreateUserAsync("Support Agent", RoleNames.SupportAgent);
            var ticket = await CreateAssignedTicketAsync(agent.Id);

            var escalation = await CreateActiveEscalationRequest(
                ticket.Id,
                agent.Id);

            var token = await GenerateAccessTokenAsync(agent);
            Authenticate(token);

            var url = $"/api/escalations/{escalation.Id}/withdraw";

            
            var firstResponse = await Client.PostAsync(url, null);
            firstResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Act
            var secondResponse = await Client.PostAsync(url, null);

            // Assert
            secondResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task WithdrawEscalation_WhenTicketIsClosed_ReturnsConflict()
        {
            // Arrange
            var agent = await CreateUserAsync("Support Agent", RoleNames.SupportAgent);
            var ticket = await CreateAssignedTicketAsync(agent.Id);

            var escalation = await CreateActiveEscalationRequest(
                ticket.Id,
                agent.Id);

            using (var scope = Factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<HelpdeskDbContext>();

                var storedTicket = await context.Tickets.FirstAsync(x => x.Id == ticket.Id);

                var closeResult = storedTicket.ChangeStatus(
                    TicketStatus.Closed,
                    agent.Id);

                closeResult.IsSuccess.Should().BeTrue();

                await context.SaveChangesAsync();
            }

            var token = await GenerateAccessTokenAsync(agent);
            Authenticate(token);

            // Act
            var response = await Client.PostAsync(
                $"/api/escalations/{escalation.Id}/withdraw",
                null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task WithdrawEscalation_WhenRequestIsValid_ReturnsNoContent()
        {
            // Arrange
            var agent = await CreateUserAsync("Support Agent", RoleNames.SupportAgent);
            var ticket = await CreateAssignedTicketAsync(agent.Id);
            var escalation = await CreateActiveEscalationRequest(ticket.Id, agent.Id);

            var token = await GenerateAccessTokenAsync(agent);
            Authenticate(token);

            // Act
            var response = await Client.PostAsync(
                $"/api/escalations/{escalation.Id}/withdraw",
                null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            using var scope = Factory.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<HelpdeskDbContext>();

            var updatedEscalation = await context.EscalationRequests
                .FirstAsync(x => x.Id == escalation.Id);

            updatedEscalation.Status.Should().Be(EscalationRequestStatus.Withdrawn);
            updatedEscalation.CompletedAt.Should().NotBeNull();

            var activities = await context.TicketActivities
                .Where(x => x.TicketId == ticket.Id)
                .ToListAsync();

            activities.Should().ContainSingle(x =>
                x.ActivityType == TicketActivityType.EscalationWithdrawn &&
                x.ActorUserId == agent.Id);
        }
    }
}
