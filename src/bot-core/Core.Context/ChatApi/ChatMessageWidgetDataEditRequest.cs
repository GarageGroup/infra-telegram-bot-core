namespace GarageGroup.Infra.Telegram.Bot;

// A state that is null is not changed, and an empty state is removed
public sealed record class ChatMessageWidgetDataEditRequest
{
    public ChatMessageWidgetDataEditRequest(int messageId)
        =>
        MessageId = messageId;

    public int MessageId { get; }

    public string? PublicData { get; init; }

    public string? ChatData { get; init; }
}
