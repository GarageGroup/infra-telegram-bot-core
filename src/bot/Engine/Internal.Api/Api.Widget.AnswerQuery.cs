using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Infra.Telegram.Bot;

partial class ChatApi
{
    public async Task AnswerWidgetQueryAsync(ChatWidgetQueryAnswerRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var @in = new BotWidgetQueryAnswerIn(widgetQueryId: request.WidgetQueryId)
        {
            Data = request.Data
        };

        var result = await botApi.AnswerWidgetQueryAsync(@in, cancellationToken).ConfigureAwait(false);
        _ = result.SuccessOrThrow(ToException);
    }
}
