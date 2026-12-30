using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Card scan at a queue kiosk.
    /// </summary>
    /// <remarks>
    /// Sent in the request body so codes stay out of URLs and server logs.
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
        /// Code read at the kiosk, scanned or typed, matched against users' attribute values; letters and digits, at most 64 characters.
        /// </summary>
        [Key(1)]
        public string? Code { get; init; }
    }
}
