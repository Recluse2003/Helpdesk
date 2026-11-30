using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.Api.Infrastructure.Persistence.Services
{
    /// <summary>
    /// Handles seeding of roles and admin account into the database on startup. 
    /// </summary>
    public static class IdentitySeeder
    {
        /// <summary>
        /// Seeds required roles (Customer, Agent, Admin).
        /// Persist them to database if they do not exist yet. 
        /// </summary>
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            var roles = new[] { RoleNames.Customer, RoleNames.SupportAgent, RoleNames.Administrator };

            foreach (var role in roles) 
            { 
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }
        }

        public static async Task SeedAdminAccountAsync(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@gmail.com";

            // Check if admin already exists
            var admin = await userManager.FindByEmailAsync(adminEmail);

            // Creates admin account if it does not already exist
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    DisplayName = "admin",
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                // Create user and assign Admin role
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, RoleNames.Administrator);
            }
        }

        public static async Task SeedAgentAccountAsync(UserManager<ApplicationUser> userManager)
        {
            var agentEmail = "agent@gmail.com";

            // Check if agent already exists
            var agent = await userManager.FindByEmailAsync(agentEmail);

            // Creates agent account if it does not already exist
            if (agent == null)
            {
                agent = new ApplicationUser
                {
                    DisplayName = "agent",
                    UserName = agentEmail,
                    Email = agentEmail,
                    EmailConfirmed = true
                };

                // Create user and assign Support Agent role
                await userManager.CreateAsync(agent, "Agent123!");
                await userManager.AddToRoleAsync(agent, RoleNames.SupportAgent);
            }
        }
    }
}
