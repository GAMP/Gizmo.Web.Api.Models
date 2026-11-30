using MessagePack;

namespace Gizmo.Web.Api.Models
{
    [MessagePackObject]
    public sealed class MobileAboutSettingsModel
    {
        /// <summary>About items in display order.</summary>
        [Key(0)]
        public MobileAboutItemSettingModel[] Items { get; init; } = [];
    }
}
