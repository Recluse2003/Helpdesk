using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using Helpdesk.Api.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Helpdesk.Tests.Integration.Features.Tickets
{
    public class ChangeTicketStatusEndpointTests : IntegrationTestBase
    {
        public ChangeTicketStatusEndpointTests(CustomWebApplicationFactory factory)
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

            var createResult = await userManager.CreateAsync(user, "Password123!");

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

        private async Task<Ticket> CreateTicketAsync(Guid creatorId, Guid? assignedAgentId = null, bool closed = false)
        {
            var ticketResult = Ticket.Create(
                "Test ticket",
                "Test ticket description.",
                creatorId,
                TicketPriority.Low);

            var ticket = ticketResult.Value;

            if (assignedAgentId.HasValue)
                ticket.Claim(assignedAgentId.Value);

            if (closed)
                ticket.ChangeStatus(TicketStatus.Closed, assignedAgentId!.Value);

            using var scope = Factory.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<HelpdeskDbContext>();

            context.Tickets.Add(ticket);
            await context.SaveChangesAsync();

            return ticket;
        }

        private void Authenticate(string token)
        {
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private async Task<HttpResponseMessage> ChangeStatusAsync(Guid ticketId, TicketStatus status)
        {
            return await Client.PatchAsJsonAsync(
                $"/api/tickets/{ticketId}/status",
                new { Status = status });
        }

        [Fact]
        public async Task ChangeStatus_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Act
            var response = await ChangeStatusAsync(
                Guid.NewGuid(),
                TicketStatus.AwaitingCustomerResponse);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ChangeStatus_WhenTicketDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act
            var response = await ChangeStatusAsync(
                Guid.NewGuid(),
                TicketStatus.Closed);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task ChangeStatus_WhenUserIsNotAuthorOfTicket_ReturnsForbidden()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var notAuthor = await CreateUserAsync(
                "NotAuthor",
                RoleNames.Customer);

            var ticket = await CreateTicketAsync(customer.Id);

            var token = await GenerateAccessTokenAsync(notAuthor);
            Authenticate(token);

            // Act
            var response = await ChangeStatusAsync(
                ticket.Id,
                TicketStatus.Closed);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task ChangeStatus_WhenUserIsNotAssignedAgentOfTicket_ReturnsForbidden()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var supportAgent = await CreateUserAsync(
                "Support Agent",
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(customer.Id);

            var token = await GenerateAccessTokenAsync(supportAgent);
            Authenticate(token);

            // Act
            var response = await ChangeStatusAsync(
                ticket.Id,
                TicketStatus.AwaitingCustomerResponse);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task ChangeStatus_WhenAuthorClosesTicket_ReturnsNoContent()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer", 
                RoleNames.Customer);

            var ticket = await CreateTicketAsync(customer.Id);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act
            var response = await ChangeStatusAsync(ticket.Id, TicketStatus.Closed);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ChangeStatus_WhenAssignedAgentResolvesTicket_ReturnsNoContent()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer", 
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Agent", 
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id);

            var token = await GenerateAccessTokenAsync(agent);
            Authenticate(token);

            // Act
            var response = await ChangeStatusAsync(ticket.Id, TicketStatus.Resolved);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ChangeStatus_WhenAdministratorReopensTicket_ReturnsNoContent()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer", 
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Agent", 
                RoleNames.SupportAgent);

            var administrator = await CreateUserAsync(
                "Administrator", 
                RoleNames.Administrator);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id,
                true);

            var token = await GenerateAccessTokenAsync(administrator);
            Authenticate(token);

            var response = await ChangeStatusAsync(ticket.Id, TicketStatus.Active);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }


    }
}
