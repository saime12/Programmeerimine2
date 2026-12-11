using KooliProjekt.Application.Authentication;
using System;
using System.Linq;

namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // USERS
            if (!context.Users.Any(u => u.Email == "admin@test.ee"))
            {
                context.Users.Add(new User
                {
                    Name = "Admin User",
                    Email = "admin@test.ee",
                    Password = PasswordHelper.Hash("Admin123!"),
                    IsAdmin = true
                });
            }

            if (!context.Users.Any(u => u.Email == "user@test.ee"))
            {
                context.Users.Add(new User
                {
                    Name = "Normal User",
                    Email = "user@test.ee",
                    Password = PasswordHelper.Hash("User123!"),
                    IsAdmin = false
                });
            }

            var sampleUser = context.Users.Local.FirstOrDefault(user => user.Email == "user@test.ee")
                ?? context.Users.FirstOrDefault(user => user.Email == "user@test.ee");

            // PROJECTS
            var sampleProject = context.Projects.FirstOrDefault(project => project.ProjectName == "Test Project");
            if (sampleProject == null && !context.Projects.Any())
            {
                sampleProject = new Project
                {
                    ProjectName = "Test Project",
                    StartDate = DateTime.Now,
                    DeadLine = DateTime.Now.AddMonths(1),
                    Budget = 5000,
                    HourlyRate = 25,
                    OwnerUser = sampleUser
                };
                context.Projects.Add(sampleProject);
            }
            else if (sampleProject != null && sampleProject.OwnerUserId == null && sampleUser != null)
            {
                sampleProject.OwnerUser = sampleUser;
            }

            if (sampleProject != null && sampleUser != null &&
                !context.ProjectTasks.Any(task => task.ProjectId == sampleProject.Id))
            {
                context.ProjectTasks.Add(new ProjectTask
                {
                    Project = sampleProject,
                    Title = "Test Task",
                    StartDate = DateTime.Now,
                    EstimatedTime = TimeSpan.FromHours(2),
                    Description = "Task for trying the public API",
                    IsCompleted = false
                });
            }


            // WORK LOGS
            if (!context.WorkLogs.Any())
                {
                context.WorkLogs.Add(new WorkLog
                {
                    Date = DateTime.Now,
                    TimeSpent = 2.5,
                    Description = "Worked on test project",
                    User = context.Users.Local.FirstOrDefault(u => u.Email == "user@test.ee")
                        ?? context.Users.FirstOrDefault(u => u.Email == "user@test.ee")
                });
            }

            var sampleWorkLog = context.WorkLogs.FirstOrDefault(log => log.Description == "Worked on test project");
            sampleUser = sampleUser ?? context.Users.FirstOrDefault(user => user.Email == "user@test.ee");
            if (sampleWorkLog != null && sampleWorkLog.UserId == null && sampleUser != null)
            {
                sampleWorkLog.User = sampleUser;
            }

            // PROJECT FILES
            if (!context.ProjectFiles.Any())
                {
                context.ProjectFiles.Add(new ProjectFile
                {
                    FileName = "test.txt",
                    FilePath = "files/test.txt",
                    UploadTime = DateTime.Now
                });
            }

            context.SaveChanges();
        }
    }
}
