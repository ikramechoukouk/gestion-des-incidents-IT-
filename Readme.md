#  Système de Gestion des Incidents IT

> Application web développée dans le cadre d'un stage ,  
> permettant de centraliser, suivre et résoudre les incidents informatiques en temps réel,  
> avec suggestion IA de technicien, chatbot intégré et tableau de bord statistique.

---

##  Table des matières

- [Aperçu](#aperçu)
- [Technologies](#technologies)
- [Architecture](#architecture)
- [Fonctionnalités avancées](#fonctionnalités-avancées)
- [Rôles & Comptes par défaut](#rôles--comptes-par-défaut)
- [Installation & Lancement](#installation--lancement)
- [Auteur](#auteur)

---

## Aperçu


- Les **utilisateurs** déclarent, suivent, annulent ou rouvrent leurs incidents
- Les **techniciens** prennent en charge les incidents et rédigent des rapports de résolution
- Les **responsables** supervisent le flux, affectent les techniciens et consultent les statistiques
- Une **IA** suggère automatiquement le technicien le plus adapté à chaque incident
- Un **chatbot** répond aux questions fréquentes des utilisateurs
- **SignalR** assure le suivi en temps réel de chaque changement de statut

---

## Technologies

| Couche          | Stack 
|---              |------------------
| Backend         | ASP.NET Core 8, C# |
| Frontend        | Razor Pages + ViewComponents |
| Base de données | PostgreSQL |
| ORM             | Entity Framework Core |
| Authentification| ASP.NET Core Identity (3 rôles) |
| Temps réel      | SignalR (notifications live) |
| IA / Suggestion | Intégration IA (affectation automatique) |
| Chatbot         | Bot intégré (dossier `Bots/`) |
| Notifications | `NotificationController` + `Notification.cs` |

---

## Architecture

```
GestionIncidents/
├── Controllers/
│   ├── AccountController.cs          # Auth (login, register, logout)
│   ├── CompteController.cs           # Gestion des comptes utilisateurs
│   ├── NotificationController.cs     # Notifications en temps réel
│   ├── ResponsableController.cs      # Dashboard responsable + stats
│   ├── TechnicienController.cs       # Prise en charge + rapports
│   └── UtilisateurController.cs      # Déclaration + suivi incidents
├── Bots/                             # Chatbot FAQ
├── Data/
│   ├── ApplicationDbContext.cs
│   └── ContextSeed.cs                # Seed rôles + 3 comptes par défaut
├── DTOs/                             # Objets de transfert de données
├── Enums/                            # Statuts, rôles, priorités
├── Hubs/                             # SignalR – notifications temps réel
├── Interfaces/                       # Contrats de services
├── Models/
│   ├── BaseUser.cs                   # IdentityUser<int> étendu
│   ├── Responsable.cs
│   ├── Technicien.cs
│   ├── Utilisateur.cs
│   ├── Incident.cs
│   ├── Notification.cs
│   └── AppSettings.cs
├── Services/                         # Logique métier (UserService, IA, etc.)
├── ViewComponents/                   # Composants Razor réutilisables
├── Styles/                           # CSS / assets
└── Program.cs                        # Seed + configuration au démarrage
```

---

## Fonctionnalités avancées

### Suggestion IA de technicien
Le système analyse les incidents entrants (type, priorité, historique) et suggère automatiquement le technicien le plus adapté, en tenant compte de sa spécialité et de sa charge de travail actuelle.

###  Chatbot intégré
Un bot répond aux questions fréquentes des utilisateurs (procédures, statuts, contacts) sans avoir à ouvrir un ticket, réduisant la charge de support de premier niveau.

###  Statistiques & Performance
- Nombre d'incidents par statut, par période, par technicien
- Temps moyen de résolution
- Taux de satisfaction utilisateurs
- Visualisation graphique sur le dashboard responsable

###  Notifications temps réel (SignalR)
Chaque changement de statut (affectation, résolution, réouverture) déclenche une notification instantanée via SignalR, sans rechargement de page.

---

## Rôles & Comptes par défaut

Au premier lancement, 3 comptes de test sont créés automatiquement :

| Rôle        | Email                       | Mot de passe 
|---          |---                          |---
| Responsable | karim.alaoui@ministere.ma   | `Responsable@2025!` 
| Technicien  | ahmed.benali@ministere.ma    | `Technicien@2025!` 
| Utilisateur | ines.cherkaoui@ministere.ma | `Utilisateur@2025!` 


---

## Installation & Lancement

### Prérequis

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/)

### Étapes

# 1. Cloner le projet
git clone https://github.com/ikramech/gestion-des-incidents-IT-.git
cd GestionIncidents

# 2. Configurer la connexion PostgreSQL dans appsettings.json
# "ConnectionStrings": {
#   "DefaultConnection": "Host=localhost;Database=GestionIncidentsDb;Username=postgres;Password=..."
# }

# 3. Restaurer les packages
dotnet restore

# 4. Appliquer les migrations
dotnet ef database update

# 5. Lancer l'application
dotnet run

> Au démarrage, les rôles et les 3 comptes par défaut sont seedés automatiquement.  
> Vérifie la console pour les logs `[ContextSeed]`.

---

## Auteur
**ikrame choukouk** 

[LinkedIn]: https://www.linkedin.com/in/ikrame-c-3ab16b275?utm_source=share&utm_campaign=share_via&utm_content=profile&utm_medium=android_app

[GitHub]:https://github.com/ikramech