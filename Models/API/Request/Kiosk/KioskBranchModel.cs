using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Branch a kiosk can be set up for.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskBranchModel : IWebApiModel
    {
        /// <summary>
        /// Branch id.
        /// </summary>
        [Key(0)]
        public int Id { get; init; }

        /// <summary>
        /// Branch name.
        /// </summary>
        [Key(1)]
        public string Name { get; init; } = string.Empty;
    }
}
