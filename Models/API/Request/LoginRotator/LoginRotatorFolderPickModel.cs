namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Folder chosen in the Windows folder dialog.
    /// </summary>
    [MessagePack.MessagePackObject]
    public sealed class LoginRotatorFolderPickModel
    {
        /// <summary>
        /// Absolute path. Empty when the dialog was cancelled.
        /// </summary>
        [MessagePack.Key(0)]
        public string? Path { get; set; }
    }
}
