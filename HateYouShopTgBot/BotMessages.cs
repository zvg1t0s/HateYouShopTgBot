using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using Telegram.Bot;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using System.Runtime.InteropServices;
using System.IO;

namespace HateYouShopTgBot
{
    internal class BotMessages
    {

        public static async void OnMessage(ITelegramBotClient client, Update update)
        {
            if (update.Type == UpdateType.Message)
            {

                Message? msg = update.Message;
                if (user.users.Find(s => s.id == msg.From.Id) == null)
                {
                    user.users.Add(new user(msg.From.Id, user.State.None));
                }



                user s = user.users.Find(s => s.id == msg.From.Id);
                if (update.Type == UpdateType.Message && msg?.Text == null & msg?.Type == MessageType.Text) return;



                if (msg?.Text == "/start")
                {
                    ReplyKeyboardMarkup keyboardCatalog = new ReplyKeyboardMarkup(button: new KeyboardButton("Каталог 🛍")) { ResizeKeyboard = true };



                    await client.SendMessage(update.Message.Chat, "Добро пожаловать в менеджер продаж HATE\\YOU SHOP❤️ \n\n Здесь вы можете выбрать себе товары из списка нашего магазина.", replyMarkup: keyboardCatalog);
                    return;
                }
                if (msg?.Text == "/help")
                {
                    await client.SendMessage(msg.Chat, "список админ комманд:\n\n-/addtype - добавить категорию товара \n-/addItem - добавить товар\n-/orders список заказов");
                    return;

                }
                if (msg?.Text == "/addtype")
                {
                    await client.SendMessage(msg.Chat, "Введите название новой категории товара.");
                    s.state = user.State.WaitingForNewItemType;
                    return;
                }
                if (msg?.Text == "/edittype")
                {
                    var itemTypes = Operations.ReadItemType();
                    var buttonLabels = new List<string>();
                    var callbackData = new List<string>();
                    foreach (var itemType in itemTypes)
                    {
                        buttonLabels.Add(itemType.Name.ToString());
                        callbackData.Add(itemType.Id.ToString());

                    }


                    var catalogItems = CreateInlineKeyboard(buttonLabels, callbackData);


                    await client.SendMessage(msg.Chat, "Выберите категорию которую хотите редактировать:", replyMarkup: catalogItems);
                    s.state = user.State.WaitingForItemTypeEditSelect;
                    return;

                }
                if (msg?.Text != null && s.state == user.State.WaitingForItemTypeEditName)
                {
                    s.itemType.Name = msg.Text;
                    Operations.UpdateItemType(s.itemType);
                    return;
                }
                if (msg?.Text == "/deletetype")
                {
                    var itemTypes = Operations.ReadItemType();
                    var buttonLabels = new List<string>();
                    var callbackData = new List<string>();
                    foreach (var itemType in itemTypes)
                    {
                        buttonLabels.Add(itemType.Name.ToString());
                        callbackData.Add(itemType.Id.ToString());

                    }


                    var catalogItems = CreateInlineKeyboard(buttonLabels, callbackData);


                    Message message = await client.SendMessage(msg.Chat, "Выберите категорию которую хотите удалить:", replyMarkup: catalogItems);
                    s.lastMessageId = message.Id;
                    s.state = user.State.WaitingForItemTypeDelete;
                    return;

                }

                if (msg?.Text != null && msg?.Text.Contains("/") == false && s.state == user.State.WaitingForNewItemType)
                {
                    s.state = user.State.None;
                    await client.SendMessage(msg.Chat, $"вы добавили новую категорию \"{msg.Text}\".");
                    var itemType = new ItemType();
                    itemType.Name = msg?.Text;
                    Operations.CreateItemType(itemType);
                    return;

                }
                if (msg?.Text?.ToLower() == "/additem")
                {
                    await client.SendMessage(msg.Chat, "Введите название нового товара.");
                    s.state = user.State.WaitingForNewItemName;

                    return;
                }
                if (s.state == user.State.WaitingForNewItemName && msg?.Text?.Contains("/") == false)
                {
                    await client.SendMessage(msg.Chat, "Введите описание нового товара.");
                    s.state = user.State.WaitingForNewItemDesc;
                    s.item.Name = msg.Text;
                    return;
                }
                if (s.state == user.State.WaitingForNewItemDesc && msg?.Text?.Contains("/") == false)
                {
                    await client.SendMessage(msg.Chat, "Отправьте фотографию товара:");
                    s.item.Description = msg.Text;
                    s.state = user.State.WaitingForNewItemPhoto;
                    return;
                }
                if (s.state == user.State.WaitingForNewItemPhoto && msg.Type == MessageType.Photo)
                {

                    s.item.imageUrl = $"ItemsPhoto/{Path.GetRandomFileName() + s.item.Name}.jpg";

                    var tgFile = await client.GetFile(update.Message.Photo[^1].FileId);

                    await using var stream = File.Create($"{s.item.imageUrl}");

                    await client.DownloadFile(tgFile, stream);
                    s.state = user.State.WaitingForNewItemSizes;
                    await client.SendMessage(msg.Chat, "Введите 1 размер который хотите добавить:");


                    return;
                }
                if (s.state == user.State.WaitingForNewItemSizes)
                {
                    if (msg.Text == "/next")
                    {

                        
                        s.state = user.State.WaitingForNewItemPrice;
                        await client.SendMessage(msg.Chat, "Введите цену для добавляемого товара.");
                        
                        return;

                    }

                    await client.SendMessage(msg.Chat, "Введите ещё 1 размер который хотите добавить или введите \"/next\" чтобы продолжить:");
                    s.item.Size += " " + msg.Text;
                    return;



                }
                if(s.state == user.State.WaitingForNewItemPrice && msg?.Text?.Contains("/") != true)
                {
                    s.item.Price = msg.Text;
                    var itemTypes = Operations.ReadItemType();
                    var buttonLabels = new List<string>();
                    var callbackData = new List<string>();
                    foreach (var itemType in itemTypes)
                    {
                        buttonLabels.Add(itemType.Name.ToString());
                        callbackData.Add(itemType.Id.ToString());

                    }


                    var catalogItems = CreateInlineKeyboard(buttonLabels, callbackData);


                    s.state = user.State.WaitingForNewItemCategory;
                    await client.SendMessage(msg.Chat, "Выберите категорию товара:", replyMarkup: catalogItems);
                    return;
                }
                {

                }
                if (msg?.Text?.ToLower() == "/deleteitem")
                {
                    var itemTypes = Operations.ReadItemType();
                    var buttonLabels = new List<string>();
                    var callbackData = new List<string>();
                    foreach (var itemType in itemTypes)
                    {
                        buttonLabels.Add(itemType.Name.ToString());
                        callbackData.Add(itemType.Id.ToString());

                    }


                    var catalogItems = CreateInlineKeyboard(buttonLabels, callbackData);


                    s.state = user.State.WaitingForItemToDelete;
                    await client.SendMessage(msg.Chat, "Выберите категорию товара:", replyMarkup: catalogItems);
                    return;
                }
                /**
                if(msg?.Text.ToLower() == "/edititem")
                {
                    var itemTypes = Operations.ReadItemType();
                    var buttonLabels = new List<string>();
                    var callbackData = new List<string>();
                    foreach (var itemType in itemTypes)
                    {
                        buttonLabels.Add(itemType.Name.ToString());
                        callbackData.Add(itemType.Id.ToString());

                    }


                    var catalogItems = CreateInlineKeyboard(buttonLabels, callbackData);


                    s.state = user.State.WaitingForItemToEdit;
                    await client.SendMessage(msg.Chat, "Выберите категорию товара:", replyMarkup: catalogItems);
                    return;
                }
                **/

                if (msg?.Text == "Каталог 🛍")
                {
                    Console.WriteLine("hhhh");

                    var itemTypes = Operations.ReadItemType();
                    var buttonLabels = new List<string>();
                    var callbackData = new List<string>();
                    foreach (var itemType in itemTypes)
                    {
                        buttonLabels.Add(itemType.Name.ToString());
                        callbackData.Add(itemType.Id.ToString());

                    }


                    var catalogItems = CreateInlineKeyboard(buttonLabels, callbackData);



                    s.state = user.State.ClientSelectedCategory;

                    Message message = await client.SendMessage(msg.Chat, "Выберите тип товара: ", replyMarkup: catalogItems);
                    s.lastMessageId = message.Id;
                    return;

                }
                if (s.state == user.State.ClientSelectedAdress && msg?.Text?.Contains("/") == false && msg?.Text.Length < 145)
                {
                    s.order.OrderAdress = msg.Text;
                    List<string> acceptorNo = new List<string>();
                    acceptorNo.Add("Да");
                    acceptorNo.Add("Изменить");
                    var acceptOrNoInline = CreateInlineKeyboard(acceptorNo, acceptorNo);
                    await client.DeleteMessage(msg.From.Id, s.lastMessageId);
                    Message message = await client.SendMessage(msg.From.Id, $"Вы выбрали адрес для доставки:\n\n\n<b>{s.order.OrderAdress}</b>\n\n\nВерно?", parseMode: ParseMode.Html, replyMarkup: acceptOrNoInline);
                    s.lastMessageId = message.Id;
                    s.state = user.State.ClientConfirmingAdress;
                    return;
                }

            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForNewItemCategory)
            {

                user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.Type = Convert.ToInt32(update.CallbackQuery.Data);
                using (var stream = new FileStream($"{user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.imageUrl}", FileMode.Open, FileAccess.Read))
                {
                    InlineKeyboardMarkup yesOrNoAccept = new InlineKeyboardMarkup(new InlineKeyboardButton[] { "Да", "Нет" });
                    Message message = await client.SendPhoto(update.CallbackQuery.From.Id, stream, $"Вы добавляете новый товар: \n<b>{user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.Name}</b> \n\r\n{user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.Description}\n\nРазмеры:{user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.Size} \n\n\nСохранить?", parseMode: ParseMode.Html, replyMarkup: yesOrNoAccept);

                    user.users.Find(s => s.id == update.CallbackQuery.From.Id).lastMessageId = message.Id;

                    user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.WaitingForNewItemAccept;
                }
                return;

            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForNewItemAccept)
            {
                if (update.CallbackQuery?.Data == "Да")
                {

                    Console.WriteLine(Operations.CreateItem(user.users?.Find(s => s.id == update.CallbackQuery?.From.Id).item));
                    await client.SendMessage(update.CallbackQuery.From.Id, "Товар успешно добавлен.");
                    await client.EditMessageReplyMarkup(update.CallbackQuery.From.Id, user.users.Find(s => s.id == update.CallbackQuery.From.Id).lastMessageId, null);
                    user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.Id = 0;

                    return;
                }
                if (update.CallbackQuery?.Data == "Нет")
                {
                    string deleteImageUrl = user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.imageUrl;
                    File.Delete(deleteImageUrl);
                    await client.DeleteMessage(update.CallbackQuery.From.Id, user.users.Find(s => s.id == update.CallbackQuery.From.Id).lastMessageId);
                    await client.SendMessage(update.CallbackQuery.From.Id, "Вы отменили добавление товара.");
                    user.users.Find(s => s.id == update.CallbackQuery.From.Id).item.Id = 0;
                    return;
                }
            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForItemTypeEditSelect)
            {
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType = Operations.ReadItemType(Convert.ToInt32(update.CallbackQuery.Data));

                await client.SendMessage(update.CallbackQuery.From.Id, $"Введите новое название для категории \"{user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType.Name}\"");
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.WaitingForItemTypeEditName;


            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForItemTypeDelete)
            {
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType = Operations.ReadItemType(Convert.ToInt32(update.CallbackQuery.Data));

                var items = Operations.ReadItem();
                await client.DeleteMessage(update.CallbackQuery.From.Id, user.users.Find(s => s.id == update.CallbackQuery.From.Id).lastMessageId);
                foreach (Item i in items)
                {
                    if (i.Type == user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType.Id)
                    {
                        await client.SendMessage(update.CallbackQuery.From.Id, "В данной  категории есть товары,\n поменяйте им категорию или удалите товары прежде чем удалять категорию!");
                        return;
                    }
                }
                Console.WriteLine(Operations.DeleteItemType(user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType));
                await client.SendMessage(update.CallbackQuery.From.Id, "Категория товара успешно удалена.");

                return;

            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForItemToDelete)
            {
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType = Operations.ReadItemType(Convert.ToInt32(update.CallbackQuery.Data));

                var items = Operations.ReadItem();
                foreach (Item i in items)
                {
                    if (i.Type == user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType.Id)
                    {
                        using (var stream = new FileStream($"{i.imageUrl}", FileMode.Open, FileAccess.Read))
                        {
                            InlineKeyboardMarkup delete = new InlineKeyboardMarkup(InlineKeyboardButton.WithCallbackData("удалить", i.Id.ToString()));
                            Message message = await client.SendPhoto(update.CallbackQuery.From.Id, stream, $"<b>{i.Name}</b> \n\r\n{i.Description}\n\nРазмеры:{i.Size} ", parseMode: ParseMode.Html, replyMarkup: delete);

                            user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemsMessageIds.Add(message.Id);

                            user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.WaitingForConcreteItemDelete;
                        }
                    }
                }
                return;
            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForConcreteItemDelete)
            {

                client.DeleteMessages(update.CallbackQuery.From.Id, user.users?.Find(s => s.id == update.CallbackQuery?.From.Id).itemsMessageIds);

                Console.WriteLine(Operations.DeleteItem(Convert.ToInt32(update.CallbackQuery.Data)));
                await client.SendMessage(update.CallbackQuery.From.Id, "Товар успешно удален.");
                user.users.Find(s => s.id == update.CallbackQuery?.From.Id).state = user.State.None;
                return;

            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForItemToEdit)
            {
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType = Operations.ReadItemType(Convert.ToInt32(update.CallbackQuery.Data));

                var items = Operations.ReadItem();
                foreach (Item i in items)
                {
                    if (i.Type == user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType.Id)
                    {
                        using (var stream = new FileStream($"{i.imageUrl}", FileMode.Open, FileAccess.Read))
                        {
                            InlineKeyboardMarkup edit = new InlineKeyboardMarkup(InlineKeyboardButton.WithCallbackData("редактировать", i.Id.ToString()));
                            Message message = await client.SendPhoto(update.CallbackQuery.From.Id, stream, $"<b>{i.Name}</b> \n\r\n{i.Description}\n\nРазмеры:{i.Size} ", parseMode: ParseMode.Html, replyMarkup: edit);

                            user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemsMessageIds.Add(message.Id);

                            user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.WaitingForConcreteItemEdit;
                        }
                    }
                }
                return;
            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.WaitingForConcreteItemEdit)
            {

                client.DeleteMessages(update.CallbackQuery.From.Id, user.users?.Find(s => s.id == update.CallbackQuery?.From.Id).itemsMessageIds);

                Console.WriteLine(Operations.DeleteItem(Convert.ToInt32(update.CallbackQuery.Data)));
                await client.SendMessage(update.CallbackQuery.From.Id, "Товар успешно удален.");
                user.users.Find(s => s.id == update.CallbackQuery?.From.Id).state = user.State.None;
                return;

            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.ClientSelectedCategory)
            {
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType = Operations.ReadItemType(Convert.ToInt32(update.CallbackQuery.Data));

                var items = Operations.ReadItem();
                foreach (Item i in items)
                {
                    if (i.Type == user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemType.Id)
                    {
                        using (var stream = new FileStream($"{i.imageUrl}", FileMode.Open, FileAccess.Read))
                        {
                            string[] sizes = i.Size.Split(" ");

                            var buttonLabels = new List<string>();
                            var callbackData = new List<string>();
                            foreach (var itemsizes in sizes)
                            {
                                if (itemsizes != "")
                                {
                                    buttonLabels.Add(itemsizes);
                                    callbackData.Add(itemsizes + " " + i.Id + " " + i.Name);
                                }

                            }
                            var sizesOfCurrentItem = CreateInlineKeyboard(buttonLabels, callbackData);

                            Message message = await client.SendPhoto(update.CallbackQuery.From.Id, stream, $"<b>{i.Name}</b> \n\r\n{i.Description}\n\nВыберите размер:", parseMode: ParseMode.Html, replyMarkup: sizesOfCurrentItem);

                            user.users.Find(s => s.id == update.CallbackQuery.From.Id).itemsMessageIds.Add(message.Id);

                            user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.ClientSelectedSize;
                        }
                    }
                }
                client.DeleteMessage(update.CallbackQuery.From.Id, user.users.Find(s => s.id == update.CallbackQuery.From.Id).lastMessageId);
                return;
            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.ClientSelectedSize)
            {
                string[] data = update.CallbackQuery.Data.Split(" ");
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).order.ItemId = Convert.ToInt32(data[1]);
                user.users.Find(s => s.id == update.CallbackQuery.From.Id).order.OrderSize = data[0];
                List<string> dileveryType = new List<string>();
                dileveryType.Add("СДЭК");
                dileveryType.Add("Почта России");
                var dileveryTypesInline = CreateInlineKeyboard(dileveryType, dileveryType);
                await client.DeleteMessages(update.CallbackQuery.From.Id, user.users?.Find(s => s.id == update.CallbackQuery?.From.Id).itemsMessageIds);
                Message message = await client.SendMessage(update.CallbackQuery.From.Id, $"Вы выбрали товар \"{data[2]}\"Выберите тип доставки:", replyMarkup: dileveryTypesInline);
                user.users.Find(s => s.id == update.CallbackQuery?.From.Id).lastMessageId = message.Id;

                user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.ClientSelectedDileveryType;

                return;
            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.ClientSelectedDileveryType)
            {
                if (update.CallbackQuery.Data == "СДЭК")
                {
                    await client.EditMessageText(update.CallbackQuery.From.Id, user.users.Find(s => s.id == update.CallbackQuery?.From.Id).lastMessageId, "<b>Вы выбрали доставку СДЭК</b>\n введите адрес отделения СДЭК для доставки.", parseMode: ParseMode.Html, replyMarkup: null);
                    user.users.Find(s => s.id == update.CallbackQuery?.From.Id).order.DileveryType = "СДЭК";
                    user.users.Find(s => s.id == update.CallbackQuery?.From.Id).state = user.State.ClientSelectedAdress;


                }
                else if (update.CallbackQuery.Data == "Почта России")
                {
                    await client.EditMessageText(update.CallbackQuery.From.Id, user.users.Find(s => s.id == update.CallbackQuery?.From.Id).lastMessageId, "<b>Вы выбрали доставку Почтой России</b>\n введите адрес отделения Почты России для доставки.", parseMode: ParseMode.Html, replyMarkup: null);
                    user.users.Find(s => s.id == update.CallbackQuery?.From.Id).order.DileveryType = "Почта России";
                    user.users.Find(s => s.id == update.CallbackQuery?.From.Id).state = user.State.ClientSelectedAdress;

                }

                return;
            }
            if (update.Type == UpdateType.CallbackQuery && user.users?.Find(s => s.id == update.CallbackQuery?.From.Id)?.state == user.State.ClientConfirmingAdress)
            {
                if(update.CallbackQuery.Data == "Да")
                {
                    var s = KeyboardButton.WithRequestContact("Отправь номер");
                    user.users.Find(s => s.id == update.CallbackQuery.From.Id).state = user.State.ClientConfirmedAdress;
                    ReplyKeyboardMarkup keyboardCatalog = new ReplyKeyboardMarkup(button: s) { ResizeKeyboard = true };
                    return;
                }
                if(update.CallbackQuery.Data == "Изменить")
                {
                    user.users.Find(s => s.id == update.CallbackQuery.From.Id).order.OrderAdress = " ";
                    client.EditMessageText(update.CallbackQuery.From.Id,user.users.Find(s => s.id == update.CallbackQuery.From.Id).lastMessageId, "Введите адрес для доставки.",replyMarkup: null);
                    user.users.Find(s => s.id == update.CallbackQuery?.From.Id).state = user.State.ClientSelectedAdress;
                    return;
                }

            }
        }
        public static InlineKeyboardMarkup CreateInlineKeyboard(List<string> buttonLabels, List<string> callbackData)
        {
            // Проверка, что количество кнопок совпадает с количеством callback данных
            if (buttonLabels.Count != callbackData.Count)
                throw new System.ArgumentException("Количество кнопок и callback данных должно совпадать.");

            var rows = new List<InlineKeyboardButton[]>();
            for (int i = 0; i < buttonLabels.Count; i++)
            {
                // Создаём новую строку каждые 3 кнопки
                if (i % 3 == 0)
                {
                    rows.Add(new InlineKeyboardButton[0]); // инициализируем новую строку
                }
                // Добавляем кнопку в текущую строку
                rows[^1] = rows[^1].Append(InlineKeyboardButton.WithCallbackData(buttonLabels[i], callbackData[i])).ToArray();
            }

            return new InlineKeyboardMarkup(rows);
        }
       
    }
}
