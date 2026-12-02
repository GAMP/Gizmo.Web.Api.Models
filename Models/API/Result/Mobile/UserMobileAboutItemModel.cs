using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class UserMobileAboutItemModel
    {
        /// <summary>Item title.</summary>
        [Key(0)]
        public string Title { get; init; } = string.Empty;

        /// <summary>External link, when configured.</summary>
        [Key(2)]
        public string? Url { get; init; }

        /// <summary>Plain text, when configured.</summary>
        [Key(3)]
        public string? Text { get; init; }

        /// <summary>Built-in icon key.</summary>
        [Key(4)]
        public string? Icon { get; init; }

        /// <summary>GUID of the icon uploaded by the operator; null shows the built-in icon of the item kind.</summary>
        [Key(5)]
        public System.Guid? IconImageGuid { get; init; }
    }
}
