using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class UserReservationHostGroupPriceSummaryModel
    {
        /// <summary>Host group ID.</summary>
        [Key(0)]
        public int HostGroupId { get; init; }

        /// <summary>Host group name.</summary>
        [Key(1)]
        public string Name { get; init; } = string.Empty;

        /// <summary>Minimum hourly price in this group, when available.</summary>
        [Key(2)]
        public decimal? MinimumHourlyPrice { get; init; }
    }
}
