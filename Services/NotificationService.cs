// Fichier: /Services/NotificationService.cs
using GestionIncidents.Data;
using GestionIncidents.interfaces;
using GestionIncidents.Models;
using System;
using System.Threading.Tasks;

namespace GestionIncidents.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateNotificationAsync(int userId, string message, string linkUrl)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                LinkUrl = linkUrl,
                IsRead = false,
                DateCreation = DateTime.UtcNow
            };

            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }
    }
}