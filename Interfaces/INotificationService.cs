// Fichier: /interfaces/INotificationService.cs
using System.Threading.Tasks;

namespace GestionIncidents.interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(int userId, string message, string linkUrl);
    }
}