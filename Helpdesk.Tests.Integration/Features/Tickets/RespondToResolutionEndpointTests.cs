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
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace Helpdesk.Tests.Integration.Features.Tickets
{
    public class RespondToResolutionEndpointTests : IntegrationTestBase
    {
        public RespondToResolutionEndpointTests(CustomWebApplicationFactory factory)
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

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var tokenService = scope.ServiceProvider
                .GetRequiredService<ITokenService>();

            var roles = await userManager.GetRolesAsync(user);

            return tokenService.GenerateAccessToken(
                user.Id,
                user.Email!,
                user.DisplayName,
                roles);
        }

        private async Task<Ticket> CreateTicketAsync(
            Guid creatorId,
            Guid assignedAgentId,
            bool resolved = true)
        {
            var ticketResult = Ticket.Create(
                "Test ticket",
                "Test ticket description.",
                creatorId,
                TicketPriority.Low);

            if (!ticketResult.IsSuccess)
                throw new InvalidOperationException(ticketResult.Error!.Description);

            var ticket = ticketResult.Value;

            ticket.Claim(assignedAgentId);

            if (resolved)
            {
                var result = ticket.ChangeStatus(
                    TicketStatus.Resolved,
                    assignedAgentId);

                if (!result.IsSuccess)
                    throw new InvalidOperationException(result.Error!.Description);
            }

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

        private async Task<HttpResponseMessage> RespondToResolutionAsync(Guid ticketId, bool isResolved)
        {
            return await Client.PostAsJsonAsync(
                $"/api/tickets/{ticketId}/resolution-response",
                new { IsResolved = isResolved });
        }

        [Fact]
        public async Task RespondToResolution_WhenUnauthenticated_ReturnsUnauthorized()
        {
            // Act
            var response = await RespondToResolutionAsync(
                Guid.NewGuid(), 
                true);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task RespondToResolution_WhenUserIsSupportAgent_ReturnsForbidden()
        {
            // Arrange
            var agent = await CreateUserAsync("Support Agent", RoleNames.SupportAgent);

            var token = await GenerateAccessTokenAsync(agent);
            Authenticate(token);

            // Act
            var response = await RespondToResolutionAsync(
                Guid.NewGuid(),
                true);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task RespondToResolution_WhenTicketDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act
            var response = await RespondToResolutionAsync(
                Guid.NewGuid(),
                true);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task RespondToResolution_WhenCustomerIsNotTicketAuthor_ReturnsForbidden()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var anotherCustomer = await CreateUserAsync(
                "Another Customer",
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Support Agent",
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id);

            var token = await GenerateAccessTokenAsync(anotherCustomer);
            Authenticate(token);

            // Act
            var response = await RespondToResolutionAsync(
                ticket.Id,
                true);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task RespondToResolution_WhenTicketIsNotResolved_ReturnsBadRequest()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Support Agent",
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id,
                resolved: false);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act
            var response = await RespondToResolutionAsync(
                ticket.Id,
                true);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task RespondToResolution_WhenCustomerAcceptsResolution_ReturnsNoContent()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Support Agent",
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act
            var response = await RespondToResolutionAsync(
                ticket.Id,
                true);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            using var scope = Factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<HelpdeskDbContext>();

            var updatedTicket = await context.Tickets
                .AsNoTracking()
                .Include(t => t.Activities)
                .SingleAsync(t => t.Id == ticket.Id);

            updatedTicket.Status.Should().Be(TicketStatus.Closed);

            updatedTicket.Activities.Should().ContainSingle(a =>
                a.ActivityType == TicketActivityType.ResolutionAccepted);
        }

        [Fact]
        public async Task RespondToResolution_WhenCustomerRejectsResolution_ReturnsNoContent()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Support Agent",
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act
            var response = await RespondToResolutionAsync(
                ticket.Id,
                false);

            var responseBody = await response.Content.ReadAsStringAsync();

            response.StatusCode.Should().Be(
                HttpStatusCode.NoContent,
                $"Response body: {responseBody}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            using var scope = Factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<HelpdeskDbContext>();

            var updatedTicket = await context.Tickets
                .AsNoTracking()
                .Include(t => t.Activities)
                .SingleAsync(t => t.Id == ticket.Id);

            updatedTicket.Status.Should().Be(TicketStatus.Active);

            updatedTicket.Activities.Should().ContainSingle(a =>
                a.ActivityType == TicketActivityType.ResolutionRejected);
        }

        [Fact]
        public async Task RespondToResolution_WhenCustomerHasAlreadyResponded_ReturnsBadRequest()
        {
            // Arrange
            var customer = await CreateUserAsync(
                "Customer",
                RoleNames.Customer);

            var agent = await CreateUserAsync(
                "Support Agent",
                RoleNames.SupportAgent);

            var ticket = await CreateTicketAsync(
                customer.Id,
                agent.Id);

            var token = await GenerateAccessTokenAsync(customer);
            Authenticate(token);

            // Act and Assert
            var firstResponse = await RespondToResolutionAsync(
                ticket.Id,
                true);

            firstResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var secondResponse = await RespondToResolutionAsync(
                ticket.Id,
                false);

            secondResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
