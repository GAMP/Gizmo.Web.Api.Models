using System.Text.Json.Serialization;
using Gizmo.Web.Api.Models.Abstractions;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// One part of a message's content.
    /// </summary>
    /// <remarks>
    /// Text, or a file attached to the message. In JSON the <c>type</c> discriminator comes first.
    /// </remarks>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(ConversationTextPartModel), "text")]
    [JsonDerivedType(typeof(ConversationAttachmentPartModel), "attachment")]
    [MessagePack.Union(0, typeof(ConversationTextPartModel))]
    [MessagePack.Union(1, typeof(ConversationAttachmentPartModel))]
    public abstract class ConversationPartModel : IWebApiModel
    {
    }
}
