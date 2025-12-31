using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace ImpostorTelegramBot
{
    internal class TelegramHandler
    {
        private readonly TelegramBotClient _botClient;
        private readonly string _botToken = "7960672546:AAF2ZXHCusvp-iCIDAgywrJpE0p_JlrFJEQ";

        public TelegramHandler()
        {
            _botClient = new TelegramBotClient(_botToken);
        }

        public async Task Iniciar()
        {
            using var cts = new CancellationTokenSource();

            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<Telegram.Bot.Types.Enums.UpdateType>() 
            };

            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                errorHandler: HandleErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: cts.Token
            );

            Console.WriteLine($"🤖 Bot {_botClient.GetMe().Result.Username} corriendo... Presiona Enter para salir.");

            Console.ReadLine();

            await cts.CancelAsync();
        }

        async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
        {
            if (update.Message is not { Text: { } messageText })
                return;

            var chatId = update.Message.Chat.Id;

            Console.WriteLine($"Mensaje recibido: {messageText}");

            await bot.SendMessage(
                chatId: chatId,
                text: $"Recibí: {messageText}",
                cancellationToken: ct
            );
        }

        Task HandleErrorAsync(ITelegramBotClient bot, Exception exception, CancellationToken ct)
        {
            var errorMessage = exception switch
            {
                ApiRequestException apiRequestException =>
                    $"Error Telegram:\n{apiRequestException.ErrorCode}\n{apiRequestException.Message}",
                _ => exception.ToString()
            };

            Console.WriteLine(errorMessage);
            return Task.CompletedTask;
        }
    }
}