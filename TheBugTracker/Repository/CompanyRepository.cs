using TheBugTracker.Data;
using TheBugTracker.Client;
using TheBugTracker.Models;
using TheBugTracker.Interfaces;
using TheBugTracker.Client.Enums;
using TheBugTracker.Client.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TheBugTracker.Client.Extensions;

namespace TheBugTracker.Repository
{
    public class CompanyRepository(IDbContextFactory<ApplicationDbContext> contextFactory, UserManager<ApplicationUser> userManager) : ICompanyRepository
    {
        public async Task<IEnumerable<ApplicationUser>> GetUsersAsync(UserInfo userInfo)
        {
            await using ApplicationDbContext context = contextFactory.CreateDbContext();

            List<ApplicationUser> users = await context.Users
                .Where(u => u.CompanyId == userInfo.CompanyId)
                .ToListAsync();

            return users;
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsersInRoleAsync(Role role, UserInfo userInfo)
        {
            IEnumerable<ApplicationUser> usersInRole = await userManager.GetUsersInRoleAsync(Enum.GetName(role)!);
            usersInRole = usersInRole.Where(u => u.CompanyId == userInfo.CompanyId);

            return usersInRole;
        }

        public async Task<Company> GetCompanyAsync(UserInfo userInfo)
        {
            await using ApplicationDbContext context = contextFactory.CreateDbContext();

            Company? company = await context.Companies
                .Include(c => c.Members)
                .FirstAsync(c => c.Id == userInfo.CompanyId);

            return company;
        }

        public async Task<DashboardDTO> GetDashboardDataAsync(UserInfo userInfo)
        {
            await using ApplicationDbContext context = contextFactory.CreateDbContext();

            IQueryable<Project> companyProjects = context.Projects
                .Where(p => p.CompanyId == userInfo.CompanyId && !p.IsArchived);

            IQueryable<Ticket> companyTickets = context.Tickets
                .Where(t => t.Project!.CompanyId == userInfo.CompanyId && !t.IsArchived);

            int totalProjectCount = await companyProjects.CountAsync();
            int totalTicketCount = await companyTickets.CountAsync();
            int resolvedTicketCount = await companyTickets.Where(t => t.Status == TicketStatus.Resolved).CountAsync();
            int openTicketCount = totalTicketCount - resolvedTicketCount;

            var recentlyUpdatedTickets = await companyTickets
                .OrderByDescending(t => t.Updated.HasValue ? t.Updated : t.Created)
                .Include(t => t.DeveloperUser)
                .Take(5)
                .Select(t => t.ToDTO())
                .ToListAsync();

            List<MonthlyTickets> ticketsOverTime = [];
            List<MonthlyTickets> resolvedOverTime = [];
            var now = DateTimeOffset.UtcNow;

            for (int monthsAgo = 12; monthsAgo >= 0; monthsAgo--)
            {
                int year = now.Year;
                int month = now.Month - monthsAgo;

                // Wrap around for previous years
                if (month <= 0)
                {
                    year -= 1;
                    month += 12;
                }

                // Find the beginning of the month
                var thisMonth = new DateTimeOffset(
                    year, 
                    month, 
                    day: 1, 
                    hour: 0, 
                    minute: 0, 
                    second: 0, 
                    TimeSpan.Zero);

                // Find the end of the month
                var nextMonth = new DateTimeOffset(
                    year: month == 12 ? year + 1 : year, 
                    month: month == 12 ? 1 : month + 1, 
                    day: 1, 
                    hour: 0, 
                    minute: 0, 
                    second: 0, 
                    TimeSpan.Zero);

                var createdCount = await companyTickets.CountAsync(t => t.Created >= thisMonth && t.Created < nextMonth);
                var resolvedCount = await companyTickets
                    .Where(t => t.Status == TicketStatus.Resolved)
                    .CountAsync(t => t.Updated.HasValue
                                     ? (t.Updated >= thisMonth && t.Updated < nextMonth)
                                     : (t.Created >= thisMonth && t.Created < nextMonth));

                // Ignore first few months if they don't have any data
                if (ticketsOverTime.Count > 0 || resolvedOverTime.Count > 0 || createdCount > 0 || resolvedCount > 0)
                {
                    ticketsOverTime.Add(new MonthlyTickets(thisMonth, createdCount));
                    resolvedOverTime.Add(new MonthlyTickets(thisMonth, resolvedCount));
                }
            }

            List<TicketPriotityCount> ticketsByPriority = await companyTickets
                .GroupBy(t => t.Priority)
                .Select(group => new TicketPriotityCount(group.Key, group.Count()))
                .ToListAsync();

            List<ProjectDTO> recentDeadlines = await companyProjects
                .OrderBy(p => now > p.EndDate ? now - p.EndDate : p.EndDate - now)
                .Take(5)
                .Select(p => p.ToDTO())
                .ToListAsync();

            List<ProjectPriorityCount> projectsByPriority = await companyProjects
                .GroupBy(p => p.Priority)
                .Select(group => new ProjectPriorityCount(group.Key, group.Count()))
                .ToListAsync();

            List<TicketStatusCount> ticketsByStatus = await companyTickets
                .GroupBy(t => t.Status)
                .Select(group => new TicketStatusCount(group.Key, group.Count()))
                .ToListAsync();

            List<ProjectTicketCount> ticketsByProject = await companyTickets
                .GroupBy(t => t.Project!.Name)
                .Select(group => new ProjectTicketCount(group.Key!, group.Count()))
                .ToListAsync();

            DashboardDTO result = new()
            {
                TotalProjectCount = totalProjectCount,
                TotalTicketCount = totalTicketCount,
                OpenTicketCount = openTicketCount,
                ResolvedTicketCount = resolvedTicketCount,
                RecentlyUpdatedTickets = recentlyUpdatedTickets,
                TicketsOverTime = ticketsOverTime,
                ResolvedOverTime = resolvedOverTime,
                TicketsByPriority = ticketsByPriority,
                RecentDeadlines = recentDeadlines,
                ProjectsByPriority = projectsByPriority,
                TicketsByStatus = ticketsByStatus,
                TicketsByProject = ticketsByProject
            };

            return result;
        }

        public async Task UpdateCompanyAsync(Company company, UserInfo userInfo)
        {
            if (!userInfo.IsInRole(Role.Admin) || company.Id != userInfo.CompanyId)
            {
                return;
            }

            await using ApplicationDbContext context = contextFactory.CreateDbContext();

            FileUpload? oldImage = null;

            if (company.Image is not null && company.Image.Id != company.ImageId)
            {
                oldImage = await context.Companies
                    .Where(c => c.Id == userInfo.CompanyId)
                    .Select(c => c.Image)
                    .FirstOrDefaultAsync();

                context.Add(company.Image);
                company.ImageId = company.Image.Id;
            }

            context.Update(company);
            await context.SaveChangesAsync();

            if (oldImage is not null)
            {
                context.Remove(oldImage);
                await context.SaveChangesAsync();
            }
        }

        public async Task AssignUserRoleAsync(string userId, Role newRole, UserInfo userInfo)
        {
            if (!userInfo.IsInRole(Role.Admin) || newRole == Role.DemoUser || userId == userInfo.UserId)
            {
                return;
            }

            ApplicationUser? userToAssign = await userManager.FindByIdAsync(userId);

            if (userToAssign?.CompanyId != userInfo.CompanyId)
            {
                return;
            }

            var originalRoles = await userManager.GetRolesAsync(userToAssign);

            if (originalRoles.Any(roleName => roleName == nameof(Role.DemoUser) || roleName == Enum.GetName(newRole)))
            {
                return;
            }

            try
            {
                var removedResult = await userManager.RemoveFromRolesAsync(userToAssign, originalRoles);

                if (!removedResult.Succeeded)
                {
                    throw new ApplicationException(string.Join(", ", removedResult.Errors.Select(e => e.Description)));
                }

                var addedResult = await userManager.AddToRoleAsync(userToAssign, Enum.GetName(newRole)!);

                if (!addedResult.Succeeded)
                {
                    throw new ApplicationException(string.Join(", ", removedResult.Errors.Select(e => e.Description)));
                }

                var notification = new Notification
                {
                    Title = "Role Changed",
                    Message = $"You have been assigned to the role of {newRole.GetDisplayName()}",
                    RecipientId = userId,
                    SenderId = userInfo.UserId,
                    Created = DateTimeOffset.UtcNow,
                    Type = NotificationType.Company
                };

                await using ApplicationDbContext context = contextFactory.CreateDbContext();
                context.Notifications.Add(notification);

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                await userManager.AddToRolesAsync(userToAssign, originalRoles);

                throw;
            }
        }
    }
}