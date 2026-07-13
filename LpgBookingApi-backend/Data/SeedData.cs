using LpgBookingApi.Entities;
using Microsoft.AspNetCore.Identity;

namespace LpgBookingApi.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {

            string[] roles = { "Admin", "Distributor", "DeliveryAgent", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

  
            var adminEmail = "admin@lpgbooking.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Role = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            var distEmail = "distributor1@lpgbooking.com";
            var distUser = await userManager.FindByEmailAsync(distEmail);
            if (distUser == null)
            {
                distUser = new ApplicationUser
                {
                    UserName = distEmail,
                    Email = distEmail,
                    Role = "Distributor",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(distUser, "Distributor@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(distUser, "Distributor");


                    var distributorProfile = new Distributor
                    {
                        UserId = distUser.Id,
                        AgencyName = "Super Gas Agency",
                        Address = "45 Ring Road, Sector 5, Mumbai",
                        ContactNumber = "9988776655",
                        InventoryCapacity = 1000,
                        CurrentStock = 450
                    };
                    await context.Distributors.AddAsync(distributorProfile);
                    await context.SaveChangesAsync();
                }
            }

            var agentEmail = "agent1@lpgbooking.com";
            var agentUser = await userManager.FindByEmailAsync(agentEmail);
            if (agentUser == null)
            {
                agentUser = new ApplicationUser
                {
                    UserName = agentEmail,
                    Email = agentEmail,
                    Role = "DeliveryAgent",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(agentUser, "Agent@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(agentUser, "DeliveryAgent");

                    var distProfile = context.Distributors.FirstOrDefault(d => d.UserId == distUser!.Id);
                    if (distProfile != null)
                    {
                        var agentProfile = new DeliveryAgent
                        {
                            UserId = agentUser.Id,
                            Name = "Ramesh Kumar",
                            Phone = "9112233445",
                            VehicleNumber = "MH-02-AB-1234",
                            DistributorId = distProfile.Id,
                            IsAvailable = true
                        };
                        await context.DeliveryAgents.AddAsync(agentProfile);
                        await context.SaveChangesAsync();
                    }
                }
            }
        }
    }
}
