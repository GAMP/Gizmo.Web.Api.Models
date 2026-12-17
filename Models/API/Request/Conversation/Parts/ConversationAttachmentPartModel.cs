using System;

namespace Gizmo.Web.Api.Models
{
    /// <summary>
    /// A file attached to a message.
    /// </summary>
    /// <remarks>
    /// The part describes the file; its content is read from the conversation's files endpoint by <see cref="FileId"/>.
    /// Today only the images of a support conversation can be read; any other file is listed by its name alone.
    /// </remarks>
    [MessagePack.MessagePackObject()]
    public sealed class ConversationAttachmentPartModel : ConversationPartModel
    {
        /// <summary>
        /// The file id, unique within the conversation.
        /// </summary>
        [MessagePack.Key(0)]
        public Guid FileId { get; init; }

        /// <summary>
        /// The file name.
        /// </summary>
        [MessagePack.Key(1)]
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// The content type of a file that can be read, an image type today; null when the file cannot be read.
        /// </summary>
        [MessagePack.Key(2)]
        public string? ContentType { get; init; }

        /// <summary>
        /// The size in bytes; null when it is not known.
        /// </summary>
        [MessagePack.Key(3)]
        public long? Size { get; init; }
    }
}
