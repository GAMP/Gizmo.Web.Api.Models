using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// A person in the queue of a kiosk location.
    /// </summary>
    /// <remarks>
    /// A person can be in several lines of the location. Position is the best one, the other values come from
    /// the line where the person is ready, otherwise from the line with the best position.
    /// </remarks>
    [MessagePackObject]
    public sealed class KioskWaitingLineEntryModel : IWebApiModel
    {
        /// <summary>
        /// Best position across the person's lines, starting at 1.
        /// </summary>
        [Key(0)]
        public int Position { get; init; }

        /// <summary>
        /// Username.
        /// </summary>
        [Key(1)]
        public string Username { get; init; } = string.Empty;

        /// <summary>
        /// Time in the queue in seconds.
        /// </summary>
        [Key(2)]
        public double WaitedTime { get; init; }

        /// <summary>
        /// Estimated wait in seconds, null when unknown.
        /// </summary>
        [Key(3)]
        public double? EstimatedWaitTime { get; init; }

        /// <summary>
        /// Number of the PC the person is expected to get, null when unknown.
        /// </summary>
        [Key(4)]
        public int? ExpectedHostNumber { get; init; }

        /// <summary>
        /// The expected PC is free for the person now.
        /// </summary>
        [Key(5)]
        public bool IsReady { get; init; }

        /// <summary>
        /// Seconds left until the person's turn passes, null when the line has no next in line timeout or the person is not ready.
        /// </summary>
        [Key(6)]
        public double? ReadyTimeLeft { get; init; }

        /// <summary>
        /// The person's turn has passed: still allowed to log in until removed, the next person is ready too.
        /// </summary>
        [Key(7)]
        public bool IsReadyTimedOut { get; init; }
    }
}
