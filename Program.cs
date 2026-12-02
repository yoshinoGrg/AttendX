using AttendX.Data;
using AttendX.Events;
using AttendX.Interfaces;
using AttendX.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);

// Dependency injection

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddScoped<IAttendanceService, AttendanceService>();

builder.Services.AddScoped<ILeaveService, LeaveService>();

// Event publishers and notification handler

builder.Services.AddSingleton<AttendanceEvents>();

builder.Services.AddSingleton<LeaveEvents>();

builder.Services.AddSingleton<NotificationService>();

var app = builder.Build();

// Subscribe to events

var notifications = app.Services
    .GetRequiredService<NotificationService>();

var attendanceEvents = app.Services
    .GetRequiredService<AttendanceEvents>();

var leaveEvents = app.Services
    .GetRequiredService<LeaveEvents>();

attendanceEvents.AttendanceMarked
    += notifications.AddNotification;

attendanceEvents.AttendanceCompleted
    += notifications.AddNotification;

leaveEvents.LeaveRequested
    += notifications.AddNotification;

leaveEvents.LeaveApproved
    += notifications.AddNotification;

leaveEvents.LeaveRejected
    += notifications.AddNotification;

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}"
);

app.Run();