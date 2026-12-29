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

        /// <summary>
        /// Gets the time, in seconds, <see cref="Time"/> would be without the reservation.
        /// Meaningful only together with <see cref="ReservationCutoffTime"/>; null then means unlimited time.
        /// </summary>
        [MessagePack.Key(7)]
        public double? TimeWithoutReservation { get; init; }

        /// <summary>
        /// Gets the moment, in UTC, at which the running session of the user will be ended for a reservation on its host,
        /// when that reservation is what limits <see cref="CreditedTime"/>.
        /// Null when no reservation limits the credited time.
        /// </summary>
        /// <remarks>
        /// A reservation can limit the credited time while the balance is what ends the plain time,
        /// so this is not always set together with <see cref="ReservationCutoffTime"/>.
        /// </remarks>
        [MessagePack.Key(8)]
        public System.DateTime? CreditedReservationCutoffTime { get; init; }

        /// <summary>
        /// Gets the time, in seconds, <see cref="CreditedTime"/> would be without the reservation.
        /// Meaningful only together with <see cref="CreditedReservationCutoffTime"/>; null then means unlimited time.
        /// </summary>
        [MessagePack.Key(9)]
        public double? CreditedTimeWithoutReservation { get; init; }

        /// <summary>
        /// Gets the moment, in UTC, since which a reservation the user is not part of holds the user's host
        /// while the session is left running. Null when there is no such reservation.
        /// </summary>
        /// <remarks>
        /// Set only where sessions are kept running when a reservation starts. Nothing is cut there,
        /// so <see cref="ReservationCutoffTime"/> and <see cref="CreditedReservationCutoffTime"/> are not set.
        /// This is when the reservation began to hold the host, which can be before the user sat down:
        /// it reads as "holds this host since", not as "in conflict since".
        /// </remarks>
        [MessagePack.Key(10)]
        public System.DateTime? ReservationConflictTime { get; init; }

        /// <summary>
        /// Gets the id of the reservation behind <see cref="ReservationConflictTime"/>.
        /// </summary>
        [MessagePack.Key(11)]
        public int? ReservationConflictId { get; init; }
    }
}
