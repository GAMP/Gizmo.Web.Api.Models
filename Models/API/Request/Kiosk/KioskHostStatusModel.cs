using System.Collections.Generic;
using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Host status shown on a kiosk host map.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskHostStatusModel : IWebApiModel
    {
        /// <summary>
        /// Host id.
        /// </summary>
        [Key(0)]
        public int HostId { get; init; }

        /// <summary>
        /// Display number.
        /// </summary>
        [Key(1)]
        public int Number { get; init; }

        /// <summary>
        /// Display name.
        /// </summary>
        [Key(2)]
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Host group name.
        /// </summary>
        [Key(3)]
        public string? HostGroupName { get; init; }

        /// <summary>
        /// Layout row position.
        /// </summary>
        [Key(4)]
        public int Row { get; init; }

        /// <summary>
        /// Layout column position.
        /// </summary>
        [Key(5)]
        public int Column { get; init; }

        /// <summary>
        /// Indicates host is locked.
        /// </summary>
        [Key(6)]
        public bool IsLocked { get; init; }

        /// <summary>
        /// Indicates host is out of order.
        /// </summary>
        [Key(7)]
        public bool IsOutOfOrder { get; init; }

        /// <summary>
        /// Indicates host is in maintenance mode.
        /// </summary>
        [Key(8)]
        public bool IsInMaintenance { get; init; }

        /// <summary>
        /// Indicates host computer is currently connected.
        /// </summary>
        [Key(9)]
        public bool IsConnected { get; init; }

        /// <summary>
        /// Active sessions on this host. Empty indicates no users logged in.
        /// </summary>
        [Key(10)]
        public IEnumerable<KioskHostSessionModel> Sessions { get; init; } = [];
    }
}
