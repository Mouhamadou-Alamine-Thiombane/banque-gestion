using BanqueGestion.Web.Data;
using BanqueGestion.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


builder.Services.AddControllersWithViews();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddScoped<ICompteService, CompteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Recherche}/{id?}");


try
{
    Console.WriteLine("🔄 Starting database initialization...");
    
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        Console.WriteLine(" Ensuring database exists...");
        var created = context.Database.EnsureCreated();
        Console.WriteLine(created ? " Database created successfully." : " Database already exists.");
        
        // Check if data already exists
        var hasData = context.Comptes.Any();
        if (!hasData)
        {
            Console.WriteLine(" Seeding database with initial data...");
            DbInitializer.Initialize(context);
            Console.WriteLine(" Database seeded successfully.");
        }
        else
        {
            Console.WriteLine("ℹ Database already contains data.");
        }
        
        
        var accountCount = context.Comptes.Count();
        var transactionCount = context.Transactions.Count();
        Console.WriteLine($"📊 Database status: {accountCount} accounts, {transactionCount} transactions");
        
        
        var accounts = context.Comptes.Take(5).Select(c => c.NumeroCompte).ToList();
        Console.WriteLine("🔍 Available accounts (first 5): " + string.Join(", ", accounts));
    }
    
    Console.WriteLine(" Database initialization completed!");
}
catch (Exception ex)
{
    Console.WriteLine($" ERROR during database initialization:");
    Console.WriteLine($"   Message: {ex.Message}");
    if (ex.InnerException != null)
    {
        Console.WriteLine($"   Inner: {ex.InnerException.Message}");
    }
    
    
    Console.WriteLine(" Application will continue without seeded data.");
}



Console.WriteLine(" BanqueGestion Application Started!");

Console.WriteLine(" URLs:");
Console.WriteLine($"   HTTP:  http://localhost:5000");
Console.WriteLine($"   HTTPS: https://localhost:5001");
Console.WriteLine(" To test:");
Console.WriteLine($"   1. Go to http://localhost:5000");
Console.WriteLine($"   2. Enter account number: C00123456");
Console.WriteLine($"   3. Or try: C00000001, C00000002, etc.");

app.Run();