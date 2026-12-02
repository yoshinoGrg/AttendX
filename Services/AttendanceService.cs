
using AttendX.Data;
using AttendX.Enums;
using AttendX.Events;
using AttendX.Interfaces;
using AttendX.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendX.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _context;
    private readonly AttendanceEvents _events;

    public AttendanceService(
        ApplicationDbContext context,
        AttendanceEvents events)
    {
        _context = context;
        _events = events;
    }

    // Get all attendance records
    public async Task<List<Attendance>> GetAllAsync()
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    // Get attendance records for a specific employee
    public async Task<List<Attendance>> GetByEmployeeAsync(
        int employeeId)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .Where(a => a.EmployeeId == employeeId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    // Employee check-in
    public async Task CheckInAsync(int employeeId)
    {
        var employee = await _context.Employees
            .FindAsync(employeeId);

        if (employee == null || !employee.IsActive)
        {
            throw new InvalidOperationException(
                "Invalid or inactive employee."
            );
        }

        DateTime now = DateTime.Now;
        DateTime today = now.Date;

        bool exists = await _context.Attendances.AnyAsync(
            a => a.EmployeeId == employeeId
            && a.Date == today
        );

        if (exists)
        {
            throw new InvalidOperationException(
                "Attendance already recorded today."
            );
        }

        bool onLeave = await _context.LeaveRequests.AnyAsync(
            l => l.EmployeeId == employeeId
            && l.Status == LeaveStatus.Approved
            && l.StartDate <= today
            && l.EndDate >= today
        );

        if (onLeave)
        {
            throw new InvalidOperationException(
                "Employee is on approved leave."
            );
        }

        var attendance = new Attendance
        {
            EmployeeId = employeeId,
            Date = today,
            CheckIn = now,

            Status = now.TimeOfDay > new TimeSpan(9, 15, 0)
                ? AttendanceStatus.Late
                : AttendanceStatus.Present
        };

        _context.Attendances.Add(attendance);

        await _context.SaveChangesAsync();

        _events.OnAttendanceMarked(
            employeeId,
            $"{employee.Name} checked in at {now:HH:mm:ss}"
        );
    }

    // Employee check-out
    public async Task CheckOutAsync(int employeeId)
    {
        DateTime today = DateTime.Today;

        var attendance = await _context.Attendances
            .FirstOrDefaultAsync(a =>
                a.EmployeeId == employeeId
                && a.Date == today
            );

        if (attendance == null || attendance.CheckIn == null)
        {
            throw new InvalidOperationException(
                "Check-in record not found."
            );
        }

        if (attendance.CheckOut != null)
        {
            throw new InvalidOperationException(
                "Employee already checked out."
            );
        }

        DateTime now = DateTime.Now;

        if (now < attendance.CheckIn.Value)
        {
            throw new InvalidOperationException(
                "Invalid check-out time."
            );
        }

        attendance.CheckOut = now;

        if (attendance.WorkingHours < 4)
        {
            attendance.Status = AttendanceStatus.HalfDay;
        }

        await _context.SaveChangesAsync();

        _events.OnAttendanceCompleted(
            employeeId,
            $"Check-out completed. Hours: {attendance.WorkingHours}"
        );
    }
}
