
using GestionIncidents.Data;
using GestionIncidents.Enums;
using GestionIncidents.interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GestionIncidents.Services
{
    public class AutoAssignmentService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AutoAssignmentService> _logger;

        public AutoAssignmentService(IServiceProvider serviceProvider, ILogger<AutoAssignmentService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Auto-Assignment Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DoWork(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred in the Auto-Assignment Service.");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }private async Task DoWork(CancellationToken stoppingToken)
{
    _logger.LogInformation("Auto-Assignment Service is running a check...");

    using (var scope = _serviceProvider.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        
        var settings = await context.AppSettings.AsNoTracking().FirstOrDefaultAsync(stoppingToken);
        
     
        if (settings == null || !settings.AutoAssignEnabled)
        {
            _logger.LogInformation("Auto-assignment is DISABLED in settings. Skipping check.");
            return; 
        }

        _logger.LogInformation($"Auto-assignment is ENABLED. Timeout is {settings.AutoAssignTimeoutMinutes} minutes.");

        var suggestionService = scope.ServiceProvider.GetRequiredService<ISuggestionService>();
        var timeLimit = DateTime.UtcNow.AddMinutes(-settings.AutoAssignTimeoutMinutes);
        
        var incidentsToAssign = await context.Incidents
            .Where(i => i.AffecteAId == null 
                        && i.Statut == IncidentStatus.Ouvert 
                        && i.DateCreation < timeLimit)
            .ToListAsync(stoppingToken);

        if (incidentsToAssign.Any())
        {
            _logger.LogInformation($"Found {incidentsToAssign.Count} incidents to auto-assign.");
            foreach (var incident in incidentsToAssign)
            {
                var suggestion = await suggestionService.GetSuggestedTechnicianAsync(incident);
                if (suggestion != null)
                {
                    incident.AffecteAId = suggestion.Id;
                    incident.Statut = IncidentStatus.EnCours;
                    context.Incidents.Update(incident);
                    _logger.LogInformation($"Incident #{incident.Id} automatically assigned to Technician #{suggestion.Id}.");
                }
            }
            await context.SaveChangesAsync(stoppingToken);
        }
        else
        {
            _logger.LogInformation("No incidents needed auto-assignment.");
        }
    }
}
    }
}