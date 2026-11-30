using System;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class MobileAboutItemSettingModel
    {
        /// <summary>Item title.</summary>
        [Key(0)]
        public string Title { get; init; } = string.Empty;

        /// <summary>File image ID of the selected icon.</summary>
        [Key(1)]
        public int IconImageId { get; init; }

        /// <summary>External link, when the item is a link.</summary>
        [Key(2)]
        public string? Url { get; init; }

        /// <summary>Plain text, when the item is a document.</summary>
        [Key(3)]
        public string? Text { get; init; }

        /// <summary>Resolved icon GUID on read.</summary>
        [Key(4)]
        public Guid? IconImageGuid { get; init; }
    }
}
