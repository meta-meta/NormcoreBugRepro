using Normal.Realtime.Serialization;

[RealtimeModel(true)]
public partial class RealtimeDispenserModel
{
    [RealtimeProperty(1, true, true)] private RealtimeSet<RealtimeRefModel> _dispensedViews;
}