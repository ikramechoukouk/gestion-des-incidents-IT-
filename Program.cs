using GestionIncidents.Data;
using GestionIncidents.Models;
using GestionIncidents.interfaces;
using GestionIncidents.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using GestionIncidents.Bots;
using GestionIncidents.Dialogs;
using Microsoft.Bot.Builder;
using GestionIncidents.Hubs;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIdentity<BaseUser, IdentityRole<int>>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISuggestionService, SuggestionService>();
builder.Services.AddHostedService<AutoAssignmentService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// --- MVC and SignalR Configuration ---
builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSignalR();

// --- Chatbot Services ---
builder.Services.AddSingleton<IStorage, MemoryStorage>();
builder.Services.AddSingleton<ConversationState>();
builder.Services.AddSingleton<UserState>();
builder.Services.AddSingleton<KnowledgeBaseService>();
builder.Services.AddSingleton<IncidentResolutionDialog>();
builder.Services.AddSingleton<MainDialog>();
builder.Services.AddTransient<IBot, IncidentManagementBot<MainDialog>>();
builder.Services.AddSingleton<BotAdapter, SignalRBotAdapter>();

var app = builder.Build();

// Seed Roles + Users
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
    var userManager = services.GetRequiredService<UserManager<BaseUser>>();

    await ContextSeed.SeedRolesAsync(roleManager);
    await ContextSeed.SeedUsersAsync(userManager);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Responsable}/{action=Index}/{id?}");

app.MapHub<ChatHub>("/chathub");

app.Run();