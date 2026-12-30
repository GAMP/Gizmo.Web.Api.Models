namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// News background image.
    /// </summary>
    [MessagePack.MessagePackObject]
    public sealed class NewsImageModel
    {
        /// <summary>
        /// Original image name. Only the extension is kept.
        /// </summary>
        [MessagePack.Key(0)]
        public string? ImageName { get; set; }

        /// <summary>
        /// Image bytes.
        /// </summary>
        [MessagePack.Key(1)]
        public byte[]? Image { get; set; }
    }
}
