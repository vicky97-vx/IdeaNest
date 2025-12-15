using Blazored.LocalStorage;
using IdeaNest;
using IdeaNest.Components;
using IdeaNest.Components.Models;
using IdeaNest.Components.Services;
using IdeaNest.Components.Services;
using IdeaNest.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using MudBlazor;
using MudBlazor.Services;
using Supabase;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages()
    .AddRazorPagesOptions(options =>
    {
        options.RootDirectory = "/Components/Pages";
    });

builder.Services.AddServerSideBlazor().AddCircuitOptions(options =>
{
    options.DetailedErrors = true;
});

builder.Services.AddBlazoredLocalStorage();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
    config.SnackbarConfiguration.HideTransitionDuration = 100;
    config.SnackbarConfiguration.ShowTransitionDuration = 100;
    config.SnackbarConfiguration.VisibleStateDuration = 2000;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});




// ✅ Configure Supabase
builder.Services.AddSingleton(provider =>
{
    var supabaseUrl = builder.Configuration["Supabase:Url"] ?? "https://tnvsnsypdxbzfzhqiqvu.supabase.co";
    var supabaseKey = builder.Configuration["Supabase:Key"] ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InRudnNuc3lwZHhiemZ6aHFpcXZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTc1Njc0NTEsImV4cCI6MjA3MzE0MzQ1MX0.bRojzcK9jq7D2beFwHWMJ54s4QmV7rN80dIzKFyQ7fc";
    var options = new SupabaseOptions
    {
        AutoConnectRealtime = true,
        AutoRefreshToken = true
    };
    var client = new Supabase.Client(supabaseUrl, supabaseKey, options);
    return client;
});

builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<StorageService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<UserState>();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddSingleton<CategoryService>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TagService>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddScoped<SiteSettingsService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<LikeService>();
builder.Services.AddScoped<NewsletterService>();
builder.Services.AddScoped<PostLogService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SupabaseService>();


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseSession();



using (var scope = app.Services.CreateScope())
{
    var supabaseService = scope.ServiceProvider.GetRequiredService<SupabaseService>();
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//app.UseAntiforgery();


app.MapRazorPages();
app.MapBlazorHub();
app.MapControllers();
app.MapFallbackToPage("/_Host");




app.Run();