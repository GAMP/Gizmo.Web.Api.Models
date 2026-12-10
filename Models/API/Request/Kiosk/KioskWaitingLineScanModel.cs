using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Card scan at a queue kiosk.
    /// </summary>
    /// <remarks>
    /// Sent in the request body so card numbers stay out of URLs and server logs.
    /// </remarks>
    [MessagePackObject]
    public sealed class KioskWaitingLineScanModel : IWebApiModel
    {
        /// <summary>
        /// Branch id of the kiosk.
        /// </summary>
        [Key(0)]
        public int BranchId { get; init; }

        /// <summary>
        /// Card number (user identification), letters and digits, at most 64 characters.
        /// </summary>
        [Key(1)]
        public string? CardNumber { get; init; }
    }
}
