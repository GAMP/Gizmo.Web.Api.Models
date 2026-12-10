using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Filter for the kiosk host layout list.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskHostLayoutGroupsFilter : IUriParametersQuery
    {
        /// <summary>
        /// Branch id.
        /// </summary>
        [Key(0)]
        public int BranchId { get; init; }
    }
}
