using System;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class BranchPhotoModel
    {
        /// <summary>File image ID.</summary>
        [Key(0)]
        public int ImageId { get; init; }

        /// <summary>GUID of the stored image.</summary>
        [Key(1)]
        public Guid ImageGuid { get; init; }

        /// <summary>File image ID of the small copy for cards, when one was made.</summary>
        [Key(2)]
        public int? ThumbnailImageId { get; init; }

        /// <summary>GUID of the small copy for cards, when one was made.</summary>
        [Key(3)]
        public Guid? ThumbnailImageGuid { get; init; }
    }
}
