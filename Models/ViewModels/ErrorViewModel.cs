// Models/ViewModels/ErrorViewModel.cs
using System;

namespace Leave_Management_System.Models.ViewModels
{
    public class ErrorViewModel
    {
        /// <summary>
        /// A short, user-friendly error message.
        /// </summary>
        public string Message { get; set; } = "An unexpected error occurred.";

        /// <summary>
        /// Optional detailed information for diagnostics (avoid showing to end users in production).
        /// </summary>
        public string? Details { get; set; }

        /// <summary>
        /// Correlation id or request id to help trace logs.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Helper to decide whether to show the RequestId in the UI.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrWhiteSpace(RequestId);

        public ErrorViewModel() { }

        public ErrorViewModel(string message, string? details = null, string? requestId = null)
        {
            Message = message ?? Message;
            Details = details;
            RequestId = requestId;
        }
    }
}