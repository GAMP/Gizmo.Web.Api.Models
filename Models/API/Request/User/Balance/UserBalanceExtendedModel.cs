namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Extended user balance model.
    /// </summary>
    [MessagePack.MessagePackObject()]
    public sealed class UserBalanceExtendedModel : IWebApiModel
    {
        /// <summary>
        /// Gets overall user balance.
        /// </summary>
        [MessagePack.Key(0)]
        public decimal Balance { get; init; }

        /// <summary>
        /// Gets points balance.
        /// </summary>
        [MessagePack.Key(1)]
        public int Points { get; init; }

        /// <summary>
        /// Gets total deposits.
        /// </summary>
        [MessagePack.Key(2)]
        public decimal Deposits { get; init; }

        /// <summary>
        /// Gets total time.
        /// </summary>
        [MessagePack.Key(3)]
        public double? Time { get; init; }

        /// <summary>
        /// Gets total credited time.
        /// </summary>
        [MessagePack.Key(4)]
        public double? CreditedTime { get; init; }

        /// <summary>
        /// Gets the moment, in UTC, at which the running session of the user will be ended for a reservation on its host.
        /// Null when no reservation limits the time.
        /// </summary>
        /// <remarks>
        /// <see cref="Time"/> and <see cref="CreditedTime"/> already stop at this moment.
        /// </remarks>
        [MessagePack.Key(5)]
        public System.DateTime? ReservationCutoffTime { get; init; }

        /// <summary>
        /// Gets the id of the reservation behind <see cref="ReservationCutoffTime"/>.
        /// Null when no reservation limits the time.
        /// </summary>
        [MessagePack.Key(6)]
        public int? ReservationCutoffId { get; init; }
    }
}
