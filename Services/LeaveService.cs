using AttendX.Data;
using AttendX.Enums;
using AttendX.Events;
using AttendX.Interfaces;
using AttendX.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendX.Services;

public class LeaveService : ILeaveService
{
    private readonly ApplicationDbContext _context;

    private readonly LeaveEvents _events;

    public LeaveService(
        ApplicationDbContext context,
        LeaveEvents events
    )
    {
        _context = context;
        _events = events;
    }

    public async Task<List<LeaveRequest>> GetAllAsync()
    {
        return await _context.LeaveRequests
            .Include(l => l.Employee)
            .OrderByDescending(l => l.AppliedOn)
            .ToListAsync();
    }

    public async Task ApplyAsync(LeaveRequest request)
    {
        var employee = await _context.Employees
            .FindAsync(request.EmployeeId);

        if (employee == null || !employee.IsActive)
        {
            throw new InvalidOperationException(
                "Invalid employee."
            );
        }

        request.StartDate = request.StartDate.Date;
        request.EndDate = request.EndDate.Date;

        if (request.StartDate < DateTime.Today
            || request.EndDate < request.StartDate)
        {
            throw new InvalidOperationException(
                "Invalid leave dates."
            );
        }

        if (!Enum.IsDefined(request.LeaveType)
            || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new InvalidOperationException(
                "Invalid leave type or reason."
            );
        }

        if (request.LeaveType != LeaveType.Unpaid
            && request.TotalDays > employee.LeaveBalance)
        {
            throw new InvalidOperationException(
                "Insufficient leave balance."
            );
        }

        bool overlap = await _context.LeaveRequests.AnyAsync(
            l => l.EmployeeId == request.EmployeeId
            && (l.Status == LeaveStatus.Pending
                || l.Status == LeaveStatus.Approved)
            && l.StartDate <= request.EndDate
            && l.EndDate >= request.StartDate
        );

        if (overlap)
        {
            throw new InvalidOperationException(
                "Overlapping leave request exists."
            );
        }

        request.Status = LeaveStatus.Pending;
        request.AppliedOn = DateTime.Now;
        request.ReviewedOn = null;
        request.AdminRemarks = null;

        _context.LeaveRequests.Add(request);

        await _context.SaveChangesAsync();

        _events.OnLeaveRequested(
            employee.EmployeeId,
            $"Leave requested for {request.TotalDays} days."
        );
    }

    public async Task ApproveAsync(int leaveId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var request = await _context.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(l => l.LeaveId == leaveId);

        if (request == null
            || request.Status != LeaveStatus.Pending
            || request.Employee == null
            || !request.Employee.IsActive)
        {
            throw new InvalidOperationException(
                "Invalid leave request."
            );
        }

        bool attendanceExists =
            await _context.Attendances.AnyAsync(a =>
                a.EmployeeId == request.EmployeeId
                && a.Date >= request.StartDate
                && a.Date <= request.EndDate
                && a.CheckIn != null
            );

        if (attendanceExists)
        {
            throw new InvalidOperationException(
                "Attendance exists for requested leave dates."
            );
        }

        if (request.LeaveType != LeaveType.Unpaid)
        {
            if (request.Employee.LeaveBalance
                < request.TotalDays)
            {
                throw new InvalidOperationException(
                    "Insufficient leave balance."
                );
            }

            request.Employee.LeaveBalance -= request.TotalDays;
        }

        request.Status = LeaveStatus.Approved;
        request.ReviewedOn = DateTime.Now;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        _events.OnLeaveApproved(
            request.EmployeeId,
            "Leave request approved."
        );
    }

    public async Task RejectAsync(int leaveId)
    {
        var request = await _context.LeaveRequests
            .FindAsync(leaveId);

        if (request == null
            || request.Status != LeaveStatus.Pending)
        {
            throw new InvalidOperationException(
                "Invalid leave request."
            );
        }

        request.Status = LeaveStatus.Rejected;
        request.ReviewedOn = DateTime.Now;

        await _context.SaveChangesAsync();

        _events.OnLeaveRejected(
            request.EmployeeId,
            "Leave request rejected."
        );
    }
}