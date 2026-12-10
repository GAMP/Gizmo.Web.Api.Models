using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Active user session on a kiosk host map.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskHostSessionModel : IWebApiModel
    {
        /// <summary>
        /// Username, null for a guest session.
        /// </summary>
        [Key(0)]
        public string? Username { get; init; }

        /// <summary>
        /// Session state.
        /// </summary>
        [Key(1)]
        public UserSessionState State { get; init; }

        /// <summary>
        /// Total session running duration in seconds, independent of billing.
        /// </summary>
        [Key(2)]
        public double Span { get; init; }

        /// <summary>
        /// Remaining credited time in seconds. Null indicates unlimited time.
        /// </summary>
        [Key(3)]
        public double? CreditedTime { get; init; }
    }
}
