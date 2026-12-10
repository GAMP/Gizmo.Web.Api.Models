using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Filter for the kiosk host status query and stream.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskHostStatusFilter : IUriParametersQuery
    {
        /// <summary>
        /// Branch id, the layout must belong to it.
        /// </summary>
        [Key(0)]
        public int BranchId { get; init; }

        /// <summary>
        /// Host layout group id.
        /// </summary>
        [Key(1)]
        public int LayoutId { get; init; }
    }
}
