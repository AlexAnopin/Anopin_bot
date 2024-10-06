using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Utilities;

public static class DefaultValues
{
    public static ResponseMessage[] GetAllMessages()
    {
        return new ResponseMessage[]
        {
            new ResponseMessage()
            {
                Id = 1,
                ParseMode = MessageParse.None,
                Message = "Привет! давай для начала проверим твою подписку на мой канал"
            },

            new ResponseMessage()
            {
                Id = 2,
                ParseMode = MessageParse.None,
                Message = "Вижу твою подписку, лови подарочек!\nДержи, этот гайд по талантам для тебя. Ты сможешь узнать свой потенциал, сильные стороны, которые помогут тебе в реализации."
            },

            
            
            new ResponseMessage()
            {
                Id = 3,
                ParseMode = MessageParse.Markdown,
                Message = "Это бот нумеролога Анопиной Юлии. Меня зовут Эна. **%user.name%**, что хочешь рассчитать в первую очередь?"
            },
            
            
            new ResponseMessage()
            {
                Id = 0,
                ParseMode = MessageParse.None,
                Message = ""
            },
            
            
            
        };
    }
}