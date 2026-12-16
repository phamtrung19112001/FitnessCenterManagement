
using FitnessCenterManagement.Notifications;
using FitnessCenterManagement.Models;
using FitnessCenterManagement.Services;
using FitnessCenterManagement.Services.Strategies;
using FitnessCenterManagement.Factories;
using FitnessCenterManagement.Events;
using FitnessCenterManagement.Observers;
using FitnessCenterManagement.Services.Logging;

var builder = WebApplication.CreateBuilder(args);

// Register MVC services
builder.Services.AddControllersWithViews();

// Register Logger using Singleton DI
builder.Services.AddSingleton<ILoggerService, LoggerService>();

// Register notification services
builder.Services.AddSingleton<INotificationChannel, EmailNotificationChannel>();
builder.Services.AddSingleton<INotificationChannel, SmsNotificationChannel>();
builder.Services.AddSingleton<INotificationChannel, PushNotificationChannel>();

// Register Strategy services
builder.Services.AddSingleton<IMembershipFeeStrategy, BasicMembershipFeeStrategy>();
builder.Services.AddSingleton<IMembershipFeeStrategy, StandardMembershipFeeStrategy>();
builder.Services.AddSingleton<IMembershipFeeStrategy, VipMembershipFeeStrategy>();

builder.Services.AddSingleton<MembershipFeeCalculator>();

// Register Factory
builder.Services.AddSingleton<MembershipPlanFactory>();

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Start application
var logger = app.Services.GetRequiredService<ILoggerService>();
logger.Log("Fitness Center Management web application started.");

app.Run();
