using Microsoft.EntityFrameworkCore;
using demo.Data;
using demo.Repositories;
using demo.Repositories.Impl;
using demo.Services;
using demo.Services.Impl;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();


var connectionString = builder.Configuration.GetConnectionString("MySQLConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, 
        new MySqlServerVersion(new Version(8, 0, 21))));


builder.Services.AddScoped<IInscriptionRepository, InscriptionRepository>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inscription}/{action=Index}/{id?}");


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    

    context.Database.EnsureCreated();
    
    if (!context.Etudiants.Any())
    {
 
        context.Etudiants.AddRange(
            new demo.Entities.Etudiant { Matricule = "ET001", Nom = "Diallo", Prenom = "Fatou" },
            new demo.Entities.Etudiant { Matricule = "ET002", Nom = "Sow", Prenom = "Moussa" },
            new demo.Entities.Etudiant { Matricule = "ET003", Nom = "Kane", Prenom = "Aminata" }
        );
        
        context.AnneesScolaires.AddRange(
            new demo.Entities.AnneeScolaire { 
                Code = "2023-2024", 
                Libelle = "Année scolaire 2023-2024", 
                Status = demo.Entities.Status.EnCours 
            },
            new demo.Entities.AnneeScolaire { 
                Code = "2022-2023", 
                Libelle = "Année scolaire 2022-2023", 
                Status = demo.Entities.Status.Cloturer 
            }
        );
        
        context.Classes.AddRange(
            new demo.Entities.Classe { Code = "CP1", Libelle = "Classe Préparatoire 1" },
            new demo.Entities.Classe { Code = "CP2", Libelle = "Classe Préparatoire 2" },
            new demo.Entities.Classe { Code = "LIC1", Libelle = "Licence 1" },
            new demo.Entities.Classe { Code = "LIC2", Libelle = "Licence 2" }
        );
        
        context.SaveChanges();
    }
}

app.Run();