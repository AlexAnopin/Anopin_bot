namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IContextDirtyService 
{
    bool IsContextDirty { get; }

    void MarkContextDirty();
}

public sealed class DirtyContextService : IContextDirtyService
{
    private bool _isDirty;

    public bool IsContextDirty
    {
        get
        {
            var state = _isDirty;
            _isDirty = false;
            return state;
        }
    }


    public void MarkContextDirty()
    {
        _isDirty = true;
    }
}