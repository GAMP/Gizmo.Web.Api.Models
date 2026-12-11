namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Outcome of a card scan at a queue kiosk.
    /// </summary>
    public enum KioskWaitingLineScanResult
    {
        /// <summary>
        /// The person joined the queue of the location.
        /// </summary>
        Joined = 0,

        /// <summary>
        /// The person was in the queue and left it.
        /// </summary>
        Left = 1,

        /// <summary>
        /// No queue and a free PC the person may use, nothing joined.
        /// </summary>
        GoNow = 2,

        /// <summary>
        /// No member has this card number.
        /// </summary>
        UnknownCard = 3,

        /// <summary>
        /// The member is banned.
        /// </summary>
        Banned = 4,

        /// <summary>
        /// The member's age login hours forbid a login now or within the next 30 minutes.
        /// </summary>
        AgeRestricted = 5,

        /// <summary>
        /// The member is logged in on a PC at any location.
        /// </summary>
        AlreadyLoggedIn = 6,

        /// <summary>
        /// The member's user group may not use any PC group of the location.
        /// </summary>
        NotAllowed = 7,
    }
}
