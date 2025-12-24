using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models.Entities;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Services;
using Xunit;

namespace TaskManager.Api.Tests
{
    public class TaskServiceTests
    {
        private ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task Create_Get_Update_Toggle_Delete_Task()
        {
            using var context = CreateContext("task_db");
            var user = new User { Email = "u2@e.com", Username = "u2", Password = "p", CreatedAt = DateTime.UtcNow };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var project = new Project { Title = "P1", Description = "d", UserId = user.Id, CreatedAt = DateTime.UtcNow };
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var service = new TaskService(context);

            var dto = new TaskDTO { Title = "Task 1", Description = "TDesc" };
            var created = await service.CreateTaskAsync(project.Id, dto, user.Id);
            Assert.NotNull(created);
            Assert.Equal("Task 1", created.Title);

            var tasks = await service.GetTasksByProjectAsync(project.Id, user.Id);
            Assert.Single(tasks);

            // Update
            created.Title = "Task 1 Updated";
            var updated = await service.UpdateTaskAsync(created.Id.Value, created, user.Id);
            Assert.Equal("Task 1 Updated", updated.Title);

            // Toggle
            var toggled = await service.ToggleTaskCompletionAsync(created.Id.Value, user.Id);
            Assert.True(toggled.Completed);
            var toggled2 = await service.ToggleTaskCompletionAsync(created.Id.Value, user.Id);
            Assert.False(toggled2.Completed);

            // Delete
            await service.DeleteTaskAsync(created.Id.Value, user.Id);
            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await service.UpdateTaskAsync(created.Id.Value, created, user.Id));
        }
    }
}
