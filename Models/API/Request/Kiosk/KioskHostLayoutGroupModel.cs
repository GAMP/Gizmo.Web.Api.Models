using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Host layout a kiosk can show.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskHostLayoutGroupModel : IWebApiModel
    {
        /// <summary>
        /// Host layout group id.
        /// </summary>
        [Key(0)]
        public int Id { get; init; }

        /// <summary>
        /// Host layout group name.
        /// </summary>
        [Key(1)]
        public string Name { get; init; } = string.Empty;
    }
}
