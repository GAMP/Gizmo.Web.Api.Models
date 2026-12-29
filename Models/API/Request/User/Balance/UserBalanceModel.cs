namespace Gizmo.Web.Api.Models
{
    /// <inheritdoc cref="IUserBalanceModel"></inheritdoc>
    [MessagePack.MessagePackObject]
    public sealed class UserBalanceModel : IUserBalanceModel
    {
        /// <inheritdoc/>
        [MessagePack.Key(0)]
        public double? AvailableCreditedTime { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(1)]
        public double? AvailableTime { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(2)]
        public decimal Deposits { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(3)]
        public decimal OnInvoicedUsage { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(4)]
        public decimal OnInvoices { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(5)]
        public decimal OnUninvoicedUsage { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(6)]
        public int Points { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(7)]
        public double TimeFixed { get; init; }

        /// <inheritdoc/>
        [MessagePack.Key(8)]
        public double TimeProduct { get; init; }

        /// <summary>
        /// Gets the moment, in UTC, at which the running session of the user will be ended for a reservation on its host,
        /// when that reservation is what limits <see cref="AvailableCreditedTime"/>.
        /// Null when no reservation limits the credited time.
        /// </summary>
        /// <remarks>
        /// The credited time is the figure the client shows, so this is the cut the client explains.
        /// <see cref="AvailableCreditedTime"/> already stops at this moment.
        /// </remarks>
        [MessagePack.Key(9)]
        public System.DateTime? CreditedReservationCutoffTime { get; init; }

        /// <summary>
        /// Gets the time, in seconds, <see cref="AvailableCreditedTime"/> would be without the reservation.
        /// Meaningful only together with <see cref="CreditedReservationCutoffTime"/>; null then means unlimited time.
        /// </summary>
        [MessagePack.Key(10)]
        public double? CreditedTimeWithoutReservation { get; init; }

        /// <inheritdoc/>
        [MessagePack.IgnoreMember()]
        public decimal Balance
        {
            get { return Deposits - OnInvoices - OnUninvoicedUsage; }
        }

        /// <inheritdoc/>
        [MessagePack.IgnoreMember()]
        public double TimeProductBalance
        {
            get { return TimeProduct + TimeFixed; }
        }

        /// <inheritdoc/>
        [MessagePack.IgnoreMember()]
        public decimal UsageBalance
        {
            get { return OnInvoicedUsage + OnUninvoicedUsage; }
        }

        /// <inheritdoc/>
        [MessagePack.IgnoreMember()]
        public decimal TotalOutstanding
        {
            get { return OnInvoices + OnUninvoicedUsage; }
        }
    }
}
