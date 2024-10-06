namespace Anopin.TelegramBot.Services.Interfaces;

public interface IChatListenerFactory
{
    void SetListener(long chatId, IChatCustomPipeline chatCustomPipeline);

    void ClearListener(long chatId);
    
    IChatCustomPipeline? GetListener(long chatId);
}