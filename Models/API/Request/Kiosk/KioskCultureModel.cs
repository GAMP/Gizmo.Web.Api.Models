using Gizmo.Web.Api.Models.Abstractions;
using MessagePack;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// Culture and currency settings a kiosk applies at start.
    /// </summary>
    /// <remarks>
    /// Mirrors the server default culture and currency options, null values mean the culture default.
    /// </remarks>
    [MessagePackObject]
    public sealed class KioskCultureModel : IWebApiModel
    {
        /// <summary>
        /// Default culture name.
        /// </summary>
        [Key(0)]
        public string? DefaultCulture { get; init; }

        /// <summary>
        /// Currency code.
        /// </summary>
        [Key(1)]
        public string? CurrencyCode { get; init; }

        /// <summary>
        /// Currency symbol.
        /// </summary>
        [Key(2)]
        public string? CurrencySymbol { get; init; }

        /// <summary>
        /// Currency decimal digits.
        /// </summary>
        [Key(3)]
        public int? CurrencyDecimalDigits { get; init; }

        /// <summary>
        /// Currency decimal separator.
        /// </summary>
        [Key(4)]
        public string? CurrencyDecimalSeparator { get; init; }

        /// <summary>
        /// Currency group separator.
        /// </summary>
        [Key(5)]
        public string? CurrencyGroupSeparator { get; init; }
    }
}
