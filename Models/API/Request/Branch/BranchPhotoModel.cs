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
    }
}
