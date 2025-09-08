using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace SecuredRoleBasedLogin.Data
{
	public static class SeedData
	{
		public static async Task InitializeAsync(IServiceProvider serviceProvider)
		{
			var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
			var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

			string[] roles = new[] { "Admin", "User" };
			foreach (var role in roles)
			{
				if (!await roleManager.RoleExistsAsync(role))
				{
					await roleManager.CreateAsync(new IdentityRole(role));
				}
			}

			// Seed admin user
			var adminUser = await userManager.FindByNameAsync("admin");
			if (adminUser == null)
			{
				adminUser = new IdentityUser { UserName = "admin", Email = "admin@example.com", EmailConfirmed = true };
				await userManager.CreateAsync(adminUser, "Admin@123");
				await userManager.AddToRoleAsync(adminUser, "Admin");
			}

			// Seed normal user
			var normalUser = await userManager.FindByNameAsync("user1");
			if (normalUser == null)
			{
				normalUser = new IdentityUser { UserName = "user1", Email = "user1@example.com", EmailConfirmed = true };
				await userManager.CreateAsync(normalUser, "User@123");
				await userManager.AddToRoleAsync(normalUser, "User");
			}
		}
	}
}
