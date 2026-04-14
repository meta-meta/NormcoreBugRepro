using Normal.Realtime;

[RealtimeModel]
public partial class RealtimeRefModel
{
    [RealtimeProperty(1, true, true)] private RealtimeView _viewRef;
    [RealtimeProperty(2, true, false)] private int _dispensedByUserID;
}