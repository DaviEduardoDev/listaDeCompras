using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using ShoppingListApp.Components;
using ShoppingListApp.Data;
using ShoppingListApp.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Blazor Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2.5 Data Protection (Persistência do Antiforgery para o Blazor Server no Docker)
var keysDir = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "data", "keys"));
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(keysDir)
    .SetApplicationName("ShoppingListApp");

// 3. DI
builder.Services.AddScoped<IShoppingListService, ShoppingListService>();
builder.Services.AddScoped<IShoppingService, ShoppingService>();
builder.Services.AddSingleton<ICategoryService, CategoryService>();

var app = builder.Build();

// 4. Inicialização Segura (NUNCA use EnsureDeleted em Produção)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync(); 
    Console.WriteLine("--> Banco de dados inicializado com sucesso.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

// IMPORTANTE: Antiforgery deve vir antes do roteamento de assets e componentes
app.UseAntiforgery();

// O MapStaticAssets resolve fingerprints e serve os arquivos corretamente no .NET 10
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();