using MessagePack;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Products availability for a host group.
    /// </summary>
    [Serializable, MessagePackObject]
    public sealed class HostGroupProductAvailabilityModel
    {
        #region PROPERTIES

        /// <summary>
        /// The availability of the products in the host group.
        /// </summary>
        [MessagePack.Key(0)]
        public IEnumerable<HostGroupProductAvailabilityItemModel> Products { get; set; } = Enumerable.Empty<HostGroupProductAvailabilityItemModel>();

        #endregion
    }
}
