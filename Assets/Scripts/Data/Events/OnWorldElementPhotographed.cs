public struct OnWorldElementPhotographed : IGameEvent
{
    public IWorldMapUIElement Element;

    public OnWorldElementPhotographed(IWorldMapUIElement element)
    {
        Element = element;
    }
}