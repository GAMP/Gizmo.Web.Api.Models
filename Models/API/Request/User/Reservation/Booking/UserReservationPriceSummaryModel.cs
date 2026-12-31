using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class UserReservationPriceSummaryModel
    {
        /// <summary>Eligible host groups and their hourly prices.</summary>
        [Key(0)]
        public UserReservationHostGroupPriceSummaryModel[] HostGroups { get; init; } = [];

        /// <summary>Minimum hourly price across eligible groups.</summary>
        [Key(1)]
        public decimal? MinimumHourlyPrice { get; init; }
    }
}
