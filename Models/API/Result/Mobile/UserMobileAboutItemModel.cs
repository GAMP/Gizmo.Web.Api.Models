using System;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class UserMobileAboutItemModel
    {
        /// <summary>Item title.</summary>
        [Key(0)]
        public string Title { get; init; } = string.Empty;

        /// <summary>GUID of the icon, if available.</summary>
        [Key(1)]
        public Guid? IconImageGuid { get; init; }

        /// <summary>External link, when configured.</summary>
        [Key(2)]
        public string? Url { get; init; }

        /// <summary>Plain text, when configured.</summary>
        [Key(3)]
        public string? Text { get; init; }
    }
}
