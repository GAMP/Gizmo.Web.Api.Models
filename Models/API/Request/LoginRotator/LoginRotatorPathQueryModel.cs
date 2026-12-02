using Gizmo.Web.Api.Models.Abstractions;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Login rotator folder query.
    /// </summary>
    [MessagePack.MessagePackObject]
    public sealed class LoginRotatorPathQueryModel : IUriParametersQuery
    {
        /// <summary>
        /// Absolute folder on the server to open first.
        /// </summary>
        [MessagePack.Key(0)]
        public string? Path { get; init; }
    }
}
