using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Infra.Telegram.Bot;

partial class ChatApi
{
    public async Task EditMessageWidgetDataAsync(ChatMessageWidgetDataEditRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var @in = new BotMessageWidgetDataEditIn(chatId: chatId, messageId: request.MessageId)
        {
            PublicData = request.PublicData,
            ChatData = request.ChatData
        };

        var result = await botApi.EditMessageWidgetDataAsync(@in, cancellationToken).ConfigureAwait(false);
        _ = result.SuccessOrThrow(ToException);
    }
}
