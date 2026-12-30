using System;
using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Outcome of a card scan at a queue kiosk.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskWaitingLineScanResultModel : IWebApiModel
    {
        /// <summary>
        /// Outcome.
        /// </summary>
        [Key(0)]
        public KioskWaitingLineScanResult Result { get; init; }

        /// <summary>
        /// Best position after joining, set for <see cref="KioskWaitingLineScanResult.Joined"/>.
        /// </summary>
        [Key(1)]
        public int? Position { get; init; }

        /// <summary>
        /// Estimated wait in seconds after joining, null when unknown.
        /// </summary>
        [Key(2)]
        public double? EstimatedWaitTime { get; init; }

        /// <summary>
        /// Number of the free PC, set for <see cref="KioskWaitingLineScanResult.GoNow"/>.
        /// </summary>
        [Key(3)]
        public int? HostNumber { get; init; }

        /// <summary>
        /// UTC end of the ban for <see cref="KioskWaitingLineScanResult.Banned"/>, null when the ban has no end date.
        /// </summary>
        /// <remarks>
        /// The ban reason is never sent to a public screen.
        /// </remarks>
        [Key(4)]
        public DateTime? BanEndDate { get; init; }
    }
}
