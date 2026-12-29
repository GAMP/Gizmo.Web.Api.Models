using System;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Remote control session creation model.
    /// </summary>
    [MessagePack.MessagePackObject]
    public sealed class RemoteControlSessionCreateResultModel : IWebApiModel
    {
        /// <summary>
        /// The Id of the remote control session.
        /// </summary>
        [MessagePack.Key(0)]
        public Guid Id { get; set; }

        /// <summary>
        /// The key a viewer joins the remote control session with.
        /// </summary>
        /// <remarks>
        /// Issued for this request and tied to what the caller may do, see <see cref="CanControl"/>.
        /// It is not the access key the host's screen caster connects with.
        /// </remarks>
        [MessagePack.Key(1)]
        public string AccessKey { get; set; } = null!;

        /// <summary>
        /// Desktop url.
        /// </summary>
        [MessagePack.Key(2)]
        public string DesktopUrl { get; set; } = null!;

        /// <summary>
        /// Optional viewer URL.
        /// </summary>
        [MessagePack.Key(3)]
        public string? ViewerUrl
        {
            get; init;
        } = null!;

        /// <summary>
        /// Whether the caller may control the host, and not only watch it.
        /// </summary>
        /// <remarks>
        /// The server enforces this for <see cref="AccessKey"/>: a viewer that joined with a key that may only watch
        /// has its input dropped. Null when the server did not say, which an older server does not.
        /// </remarks>
        [MessagePack.Key(4)]
        public bool? CanControl { get; init; }
    }
}
