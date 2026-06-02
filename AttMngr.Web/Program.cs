using AttMngr.Web.Data;
using AttMngr.Web.Services;
using AttMngr.Web.Services.Commands;
using AttMngr.Web.Services.Parsing;
using AttMngr.Web.Services.Queue;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<IAdmsIngestionService, AdmsIngestionService>();
builder.Services.AddScoped<ICommandQueueService, CommandQueueService>();
builder.Services.AddScoped<IAdmsCommandBuilder, AdmsCommandBuilder>();

builder.Services.AddScoped<IAdmsLineParser, UserInfoLineParser>();
builder.Services.AddScoped<IAdmsLineParser, BioDataLineParser>();
builder.Services.AddScoped<IAdmsLineParser, FingerTmpLineParser>();
builder.Services.AddScoped<IAdmsLineParser, CommandResultLineParser>();
builder.Services.AddScoped<IAdmsLineParser, OptionLineParser>();
builder.Services.AddScoped<IAdmsPayloadParser, AdmsPayloadParser>();

var app = builder.Build();

await DbInitializer.InitializeAsync(app.Services, app.Logger);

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
    pattern: "{controller=Devices}/{action=Index}/{id?}");

app.Run();
