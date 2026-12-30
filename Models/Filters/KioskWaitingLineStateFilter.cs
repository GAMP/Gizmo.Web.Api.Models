using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Filter for the kiosk queue query and stream.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskWaitingLineStateFilter : IUriParametersQuery
    {
        /// <summary>
        /// Branch id.
        /// </summary>
        [Key(0)]
        public int BranchId { get; init; }
    }
}
