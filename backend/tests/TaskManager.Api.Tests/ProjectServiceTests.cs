using System;
using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models.Entities;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Services;
using Xunit;

namespace TaskManager.Api.Tests
{
    public class ProjectServiceTests
    {
        private ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task Create_Get_Update_Delete_Project()
        {
            using var context = CreateContext("proj_db");
            var user = new User { Email = "u@e.com", Username = "u", Password = "p", CreatedAt = DateTime.UtcNow };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new ProjectService(context);

            var dto = new ProjectDTO { Title = "Test Project", Description = "Desc" };
            var created = await service.CreateProjectAsync(dto, user.Id);
            Assert.NotNull(created);
            Assert.Equal("Test Project", created.Title);

            var all = await service.GetAllProjectsByUserAsync(user.Id);
            Assert.Single(all);

            var fetched = await service.GetProjectByIdAsync(created.Id.Value, user.Id);
            Assert.Equal(created.Id, fetched.Id);

            // Update
            created.Title = "Updated";
            var updated = await service.UpdateProjectAsync(created.Id.Value, created, user.Id);
            Assert.Equal("Updated", updated.Title);

            // Progress with tasks
            // add tasks
            context.Tasks.Add(new TaskItem { Title = "t1", ProjectId = created.Id.Value, Completed = true, CreatedAt = DateTime.UtcNow });
            context.Tasks.Add(new TaskItem { Title = "t2", ProjectId = created.Id.Value, Completed = false, CreatedAt = DateTime.UtcNow });
            await context.SaveChangesAsync();

            var progress = await service.GetProjectProgressAsync(created.Id.Value, user.Id);
            Assert.Equal(2, progress.TotalTasks);
            Assert.Equal(1, progress.CompletedTasks);

            // Delete
            await service.DeleteProjectAsync(created.Id.Value, user.Id);
            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await service.GetProjectByIdAsync(created.Id.Value, user.Id));
        }
    }
}
