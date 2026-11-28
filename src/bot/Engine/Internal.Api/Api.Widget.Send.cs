using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Infra.Telegram.Bot;

partial class ChatApi
{
    public async Task<BotMessage> SendWidgetAsync(ChatWidgetSendRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var @in = new BotWidgetSendIn(chatId: chatId, html: request.Html)
        {
            MessageThreadId = request.MessageThreadId,
            Width = request.Width,
            Height = request.Height,
            PublicData = request.PublicData,
            ChatData = request.ChatData,
            Caption = request.Caption,
            ParseMode = request.ParseMode,
            CaptionEntities = request.CaptionEntities,
            ShowCaptionAboveMedia = request.ShowCaptionAboveMedia,
            AllowQueries = request.AllowQueries,
            IsShared = request.IsShared,
            DisableNotification = request.DisableNotification,
            ProtectContent = request.ProtectContent,
            MessageEffectId = request.MessageEffectId,
            ReplyParameters = request.ReplyParameters,
            ReplyMarkup = request.ReplyMarkup
        };

        var result = await botApi.SendWidgetAsync(@in, cancellationToken).ConfigureAwait(false);
        return result.SuccessOrThrow(ToException);
    }
}
