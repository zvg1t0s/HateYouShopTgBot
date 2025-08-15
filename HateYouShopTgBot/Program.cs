using Microsoft.VisualBasic;
using System.Reflection.Metadata.Ecma335;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace HateYouShopTgBot
{
    internal class Program
    {
        
        static void Main(string[] args)
        {


            
        // var bot = new TelegramBotClient("7764736236:AAEXHeJW65U0qH5QuWc6B-MyPK_DNw4tPUU", cancellationToken: cts.Token);
            var bot = new Host("7764736236:AAEXHeJW65U0qH5QuWc6B-MyPK_DNw4tPUU");
            bot.Start();
            bot.OnMessage += BotMessages.OnMessage;
            Console.ReadLine();
            
            
            /**
            var me =  bot.GetMe();
            bot.OnError += OnError;
            bot.OnMessage += BotMessages.OnMessage;
            bot.OnUpdate += OnUpdate;
            Console.ReadLine();
            cts.Cancel();
            
            **/
            /**
            async Task OnUpdate(Update update)
            {
                Console.WriteLine("update");
                if(update.Type == UpdateType.CallbackQuery)
                {
                   await HandleCallbackQuery(bot,update.CallbackQuery);
                }
            }
            async Task OnError(Exception exception, HandleErrorSource source)
            {
                
                 Console.WriteLine(exception); // just dump the exception to the console
            }
            async Task HandleCallbackQuery(TelegramBotClient tg, CallbackQuery callback)
            {
                
                
            }
            **/

        }

        

    }
}