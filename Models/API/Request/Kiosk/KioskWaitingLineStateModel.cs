using System.Collections.Generic;
using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Queue of a kiosk location.
    /// </summary>
    [MessagePackObject]
    public sealed class KioskWaitingLineStateModel : IWebApiModel
    {
        /// <summary>
        /// PCs of the location free for a login: not deleted, not out of order, no open session.
        /// </summary>
        [Key(0)]
        public int FreeHostCount { get; init; }

        /// <summary>
        /// People in the queue, each once, ordered by best position across their lines, then by longest wait.
        /// </summary>
        [Key(1)]
        public IEnumerable<KioskWaitingLineEntryModel> Entries { get; init; } = [];
    }
}
