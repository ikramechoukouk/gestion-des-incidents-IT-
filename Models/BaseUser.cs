using Microsoft.AspNetCore.Identity;
using GestionIncidents.Enums;
namespace GestionIncidents.Models
{
   public class BaseUser : IdentityUser<int>
  {

    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required StatutCompte Statut { get; set; } = StatutCompte.Actif;

    
    public required DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public DateTime? DateSuspension { get; set; }
    
  public UserRole Role { get; set; }
    public virtual ICollection<Incident> IncidentsCrees { get; set; } = new List<Incident>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
public virtual ICollection<Incident> IncidentsPourUtilisateur { get; set; } = new List<Incident>();




  }
}
