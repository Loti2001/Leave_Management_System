// Services/Implementations/NotificationService.cs
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Leave_Management_System.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly IEmailService _email;
        private readonly ISmsService _sms;
        private readonly IUserService _userService;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IEmailService email,
            ISmsService sms,
            IUserService userService,
            ILogger<NotificationService> logger)
        {
            _email = email;
            _sms = sms;
            _userService = userService;
            _logger = logger;
        }

        private async Task<User?> GetUserSafeAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            try
            {
                return await _userService.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to load user {UserId}", id);
                return null;
            }
        }

        private static string FormatUserWithRole(User user)
        {
            var name = !string.IsNullOrWhiteSpace(user.FullName)
                ? user.FullName
                : (!string.IsNullOrWhiteSpace(user.UserName) ? user.UserName : "User");
            var role = user.Role?.Name;
            return string.IsNullOrWhiteSpace(role) ? name : $"{name} • {role}";
        }

        // NotifyApprovalAsync: prefer the supplied approver; otherwise resolve supervisor -> HOD
        public async Task NotifyApprovalAsync(User recipient, LeaveRequest request, User? approver = null)
        {
            if (approver != null)
            {
                var approverDisplay = FormatUserWithRole(approver);
                var subject = "Leave Request Approved";
                var body = $@"
                    Hi {recipient.FullName},<br/><br/>
                    Your leave request '<b>{request.Title}</b>' from <b>{request.StartDate:yyyy-MM-dd}</b> to <b>{request.EndDate:yyyy-MM-dd}</b> has been <b>approved</b>.<br/><br/>
                    Approved by: <b>{approverDisplay}</b>.<br/><br/>
                    Regards,<br/>Leave Management System
                ";

                try { await _email.SendEmailAsync(recipient.Email, subject, body); }
                catch (Exception ex) { _logger.LogError(ex, "Failed to send approval email to {Recipient} for request {RequestId}", recipient.Email, request.Id); }

                if (!string.IsNullOrWhiteSpace(recipient.PhoneNumber))
                {
                    try
                    {
                        var smsText = $"Your leave '{request.Title}' ({request.StartDate:dd MMM}–{request.EndDate:dd MMM}) was approved by {approver.FullName}.";
                        await _sms.SendSmsAsync(recipient.PhoneNumber, smsText);
                    }
                    catch (Exception ex) { _logger.LogError(ex, "Failed to send approval SMS to {Phone} for request {RequestId}", recipient.PhoneNumber, request.Id); }
                }

                return;
            }

            // Fallback: resolve supervisor and HOD using existing fields and IUserService
            User? supervisor = null;
            User? hod = null;

            if (!string.IsNullOrWhiteSpace(request.SupervisorId))
                supervisor = await GetUserSafeAsync(request.SupervisorId);

            if (supervisor == null)
            {
                try { supervisor = await _userService.GetSupervisorForUserAsync(request.UserId); }
                catch (Exception ex) { _logger.LogWarning(ex, "GetSupervisorForUserAsync failed for user {UserId}", request.UserId); }
            }

            if (supervisor != null)
            {
                try
                {
                    hod = await _userService.GetSupervisorForUserAsync(supervisor.Id);
                    if (hod != null && string.Equals(hod.Id, supervisor.Id, StringComparison.OrdinalIgnoreCase))
                        hod = null;
                }
                catch (Exception ex) { _logger.LogWarning(ex, "GetSupervisorForUserAsync failed for supervisor {SupervisorId}", supervisor.Id); }
            }

            var approverLines = new List<string>();
            if (supervisor != null) approverLines.Add($"Supervisor: {FormatUserWithRole(supervisor)}");
            if (hod != null) approverLines.Add($"HOD: {FormatUserWithRole(hod)}");
            if (approverLines.Count == 0 && !string.IsNullOrWhiteSpace(request.SupervisorId))
                approverLines.Add($"Supervisor: {request.SupervisorId}");

            var approverSectionHtml = approverLines.Count > 0 ? string.Join("<br/>", approverLines) : "No approver information available.";

            var subjectFallback = "Leave Request Approved";
            var bodyFallback = $@"
                Hi {recipient.FullName},<br/><br/>
                Your leave request '<b>{request.Title}</b>' from <b>{request.StartDate:yyyy-MM-dd}</b> to <b>{request.EndDate:yyyy-MM-dd}</b> has been <b>approved</b>.<br/><br/>
                Approved by:<br/>{approverSectionHtml}<br/><br/>
                Regards,<br/>Leave Management System
            ";

            try { await _email.SendEmailAsync(recipient.Email, subjectFallback, bodyFallback); }
            catch (Exception ex) { _logger.LogError(ex, "Failed to send approval email to {Recipient} for request {RequestId}", recipient.Email, request.Id); }

            if (!string.IsNullOrWhiteSpace(recipient.PhoneNumber))
            {
                try
                {
                    var smsParts = new List<string>();
                    if (supervisor != null) smsParts.Add($"Supervisor: {supervisor.FullName}");
                    if (hod != null) smsParts.Add($"HOD: {hod.FullName}");
                    var smsApprovers = smsParts.Count > 0 ? string.Join(" | ", smsParts) : "Approver info unavailable";

                    var smsText = $"Your leave '{request.Title}' ({request.StartDate:dd MMM}–{request.EndDate:dd MMM}) was approved. {smsApprovers}.";
                    await _sms.SendSmsAsync(recipient.PhoneNumber, smsText);
                }
                catch (Exception ex) { _logger.LogError(ex, "Failed to send approval SMS to {Phone} for request {RequestId}", recipient.PhoneNumber, request.Id); }
            }
        }

        // NotifySupervisorNewRequestAsync unchanged (includes supervisor details)
        public async Task NotifySupervisorNewRequestAsync(User supervisor, LeaveRequest request)
        {
            if (supervisor == null) return;

            var supervisorName = !string.IsNullOrWhiteSpace(supervisor.FullName)
                ? supervisor.FullName
                : (!string.IsNullOrWhiteSpace(supervisor.UserName) ? supervisor.UserName : "Supervisor");
            var supervisorRole = supervisor.Role?.Name ?? string.Empty;

            // Try to resolve HOD for display (non-blocking)
            User? hod = null;
            try
            {
                hod = await _userService.GetSupervisorForUserAsync(supervisor.Id);
                if (hod != null && string.Equals(hod.Id, supervisor.Id, StringComparison.OrdinalIgnoreCase))
                    hod = null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to resolve HOD for supervisor {SupervisorId} when notifying about request {RequestId}", supervisor.Id, request.Id);
            }

            var hodLine = hod != null
                ? $"{(string.IsNullOrWhiteSpace(hod.FullName) ? hod.UserName ?? hod.Id : hod.FullName)}{(string.IsNullOrWhiteSpace(hod.Role?.Name) ? "" : $" • {hod.Role.Name}")}"
                : string.Empty;

            var subject = "New leave request awaiting your approval";
            var body = $@"
                Hello {supervisorName}{(string.IsNullOrWhiteSpace(supervisorRole) ? "" : $" • {supervisorRole}")},<br/><br/>
                A new leave request requires your review:<br/><br/>
                <b>Employee:</b> {request.FullName} ({request.EmployeeId})<br/>
                <b>Type:</b> {request.LeaveType?.Name ?? "N/A"}<br/>
                <b>Period:</b> {request.StartDate:dd MMM yyyy} - {request.EndDate:dd MMM yyyy}<br/>
                <b>Title:</b> {request.Title}<br/><br/>
                Approvers:<br/>
                <b>Supervisor:</b> {supervisorName}{(string.IsNullOrWhiteSpace(supervisorRole) ? "" : $" • {supervisorRole}")}<br/>" +
                (string.IsNullOrWhiteSpace(hodLine) ? "" : $"<b>HOD:</b> {hodLine}<br/>") +
                @"<br/>Please log in to the system to approve or reject this request.<br/><br/>
                Regards,<br/>Leave Management System
            ";

            try { await _email.SendEmailAsync(supervisor.Email, subject, body); }
            catch (Exception ex) { _logger.LogError(ex, "Failed to send supervisor email for request {RequestId}", request.Id); }

            if (!string.IsNullOrWhiteSpace(supervisor.PhoneNumber))
            {
                try
                {
                    var smsParts = new List<string> { $"Supervisor: {supervisorName}" };
                    if (!string.IsNullOrWhiteSpace(hodLine))
                        smsParts.Add($"HOD: {hod?.FullName ?? hodLine}");

                    var sms = $"New leave request from {request.FullName}: {request.StartDate:dd MMM}–{request.EndDate:dd MMM}. {string.Join(" | ", smsParts)}. Please review.";
                    await _sms.SendSmsAsync(supervisor.PhoneNumber, sms);
                }
                catch (Exception ex) { _logger.LogError(ex, "Failed to send supervisor SMS for request {RequestId}", request.Id); }
            }
        }

        // NotifyRejectionAsync: prefer supplied approver; otherwise fallback to resolved approvers
        public async Task NotifyRejectionAsync(User recipient, LeaveRequest request, User? approver = null)
        {
            if (approver != null)
            {
                var approverDisplay = FormatUserWithRole(approver);
                var subject = "Leave Request Rejected";
                var body = $@"
                    Hi {recipient.FullName},<br/><br/>
                    Your leave request '<b>{request.Title}</b>' from <b>{request.StartDate:yyyy-MM-dd}</b> to <b>{request.EndDate:yyyy-MM-dd}</b> has been <b>rejected</b>.<br/><br/>
                    Rejected by: <b>{approverDisplay}</b>.<br/><br/>
                    Feedback: {request.Feedback ?? "No feedback provided."}<br/><br/>
                    Regards,<br/>Leave Management System
                ";

                try { await _email.SendEmailAsync(recipient.Email, subject, body); }
                catch (Exception ex) { _logger.LogError(ex, "Failed to send rejection email to {Recipient} for request {RequestId}", recipient.Email, request.Id); }

                if (!string.IsNullOrWhiteSpace(recipient.PhoneNumber))
                {
                    try
                    {
                        var smsText = $"Your leave '{request.Title}' ({request.StartDate:dd MMM}–{request.EndDate:dd MMM}) was rejected by {approver.FullName}.";
                        await _sms.SendSmsAsync(recipient.PhoneNumber, smsText);
                    }
                    catch (Exception ex) { _logger.LogError(ex, "Failed to send rejection SMS to {Phone} for request {RequestId}", recipient.PhoneNumber, request.Id); }
                }

                return;
            }

            // Fallback: resolve supervisor and HOD
            User? supervisor = null;
            User? hod = null;

            if (!string.IsNullOrWhiteSpace(request.SupervisorId))
                supervisor = await GetUserSafeAsync(request.SupervisorId);

            if (supervisor == null)
            {
                try { supervisor = await _userService.GetSupervisorForUserAsync(request.UserId); }
                catch (Exception ex) { _logger.LogWarning(ex, "GetSupervisorForUserAsync failed for user {UserId}", request.UserId); }
            }

            if (supervisor != null)
            {
                try
                {
                    hod = await _userService.GetSupervisorForUserAsync(supervisor.Id);
                    if (hod != null && string.Equals(hod.Id, supervisor.Id, StringComparison.OrdinalIgnoreCase))
                        hod = null;
                }
                catch (Exception ex) { _logger.LogWarning(ex, "GetSupervisorForUserAsync failed for supervisor {SupervisorId}", supervisor.Id); }
            }

            var approverLines = new List<string>();
            if (supervisor != null) approverLines.Add($"Supervisor: {FormatUserWithRole(supervisor)}");
            if (hod != null) approverLines.Add($"HOD: {FormatUserWithRole(hod)}");
            if (approverLines.Count == 0 && !string.IsNullOrWhiteSpace(request.SupervisorId))
                approverLines.Add($"Supervisor: {request.SupervisorId}");

            var approverSectionHtml = approverLines.Count > 0 ? string.Join("<br/>", approverLines) : "No approver information available.";

            var subjectFallback = "Leave Request Rejected";
            var bodyFallback = $@"
                Hi {recipient.FullName},<br/><br/>
                Your leave request '<b>{request.Title}</b>' from <b>{request.StartDate:yyyy-MM-dd}</b> to <b>{request.EndDate:yyyy-MM-dd}</b> has been <b>rejected</b>.<br/><br/>
                Rejected by:<br/>{approverSectionHtml}<br/><br/>
                Feedback: {request.Feedback ?? "No feedback provided."}<br/><br/>
                Regards,<br/>Leave Management System
            ";

            try { await _email.SendEmailAsync(recipient.Email, subjectFallback, bodyFallback); }
            catch (Exception ex) { _logger.LogError(ex, "Failed to send rejection email to {Recipient} for request {RequestId}", recipient.Email, request.Id); }

            if (!string.IsNullOrWhiteSpace(recipient.PhoneNumber))
            {
                try
                {
                    var smsParts = new List<string>();
                    if (supervisor != null) smsParts.Add($"Supervisor: {supervisor.FullName}");
                    if (hod != null) smsParts.Add($"HOD: {hod.FullName}");
                    var smsApprovers = smsParts.Count > 0 ? string.Join(" | ", smsParts) : "Approver info unavailable";

                    var smsText = $"Your leave '{request.Title}' ({request.StartDate:dd MMM}–{request.EndDate:dd MMM}) was rejected. {smsApprovers}.";
                    await _sms.SendSmsAsync(recipient.PhoneNumber, smsText);
                }
                catch (Exception ex) { _logger.LogError(ex, "Failed to send rejection SMS to {Phone} for request {RequestId}", recipient.PhoneNumber, request.Id); }
            }
        }
    }
}