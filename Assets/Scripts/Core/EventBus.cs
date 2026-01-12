using System;

public static class EventBus
{
    public static Action<TileEntity> TileClicked;
    public static Action<bool, float> RoundCompleted;
    public static Action<int> RoundStarted;
    public static Action TileGone;
    public static Action EndRun;

}
