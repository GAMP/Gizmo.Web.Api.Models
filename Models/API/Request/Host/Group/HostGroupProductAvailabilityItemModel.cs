using MessagePack;

using System;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Product availability in a host group.
    /// </summary>
    [Serializable, MessagePackObject]
    public sealed class HostGroupProductAvailabilityItemModel
    {
        #region PROPERTIES

        /// <summary>
        /// The Id of the product.
        /// </summary>
        [MessagePack.Key(0)]
        public int ProductId { get; set; }

        /// <summary>
        /// Whether the product is displayed and can be used in the host group.
        /// </summary>
        [MessagePack.Key(1)]
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Whether the product can be ordered in the host group.
        /// </summary>
        [MessagePack.Key(2)]
        public bool AllowOrder { get; set; }

        #endregion
    }
}
