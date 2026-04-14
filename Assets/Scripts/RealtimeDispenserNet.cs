using System.Collections.Generic;
using System.Linq;
using Normal.Realtime;
using Normal.Realtime.Serialization;
using UnityEngine;

public class RealtimeDispenserNet : RealtimeComponent<RealtimeDispenserModel>
{

    [SerializeField] private bool clickMeToLogModelState;
    
    public int DispensedViewsByUserCount =>
        _isReady ? model.dispensedViews.Count(x => x.dispensedByUserID == realtime.clientID) : 0;

    public int DispensedViewsCount => _isReady ? model.dispensedViews.Count : 0;

    public List<RealtimeRefModel> DispensedViews =>
        _isReady ? model.dispensedViews.ToList() : new List<RealtimeRefModel>();

    public bool IsReady => _isReady;

    private bool _isReady;

    public void SetModelAddDispensedView(RealtimeView view)
    {
        model.RequestOwnership();
        model.dispensedViews.Add(new RealtimeRefModel
        {
            viewRef = view,
            dispensedByUserID = realtime.clientID
        });
    }

    public void SetModelRemoveAndDestroyAllOwned()
    {
        if (!_isReady) return;
        foreach (var dispensedView in model.dispensedViews)
        {
            if (dispensedView.viewRefRef.state != RefState.Resolved) continue;
            if (!dispensedView.viewRef.isOwnedLocallySelf) continue;
            if (!dispensedView.viewRef.preventOwnershipTakeover) continue;
            model.RequestOwnership();
            model.dispensedViews.Remove(dispensedView);
        }
    }

    public void SetModelRemoveOneUserDispensedView()
    {
        if (!_isReady) return;

        var viewToRemove = model.dispensedViews
            .FirstOrDefault(x => x.dispensedByUserID == realtime.clientID);

        if (viewToRemove != null)
        {
            model.RequestOwnership();
            model.dispensedViews.Remove(viewToRemove);
        }
    }

    public bool SetModelRemoveDispensedView(RealtimeView view)
    {
        RealtimeRefModel viewToRemove = null;
        foreach (var modelDispensedView in model.dispensedViews)
        {
            if (modelDispensedView.viewRefRef.state != RefState.Resolved) continue;
            if (modelDispensedView.viewRefRef.value != view) continue;
            viewToRemove = modelDispensedView;
            break;
        }

        if (viewToRemove == null) return false;
        model.RequestOwnership();
        return model.dispensedViews.Remove(viewToRemove);
    }

    protected override void OnRealtimeModelReplaced(RealtimeDispenserModel previousModel,
        RealtimeDispenserModel currentModel)
    {
        if (previousModel != null)
        {
            previousModel.dispensedViews.modelAdded -= OnDispensedViewAdded;
            previousModel.dispensedViews.modelRemoved -= OnDispensedViewRemoved;
        }

        if (currentModel != null)
        {
            currentModel.dispensedViews.modelAdded += OnDispensedViewAdded;
            currentModel.dispensedViews.modelRemoved += OnDispensedViewRemoved;
            foreach (var dispensedView in currentModel.dispensedViews)
                OnDispensedViewAdded(currentModel.dispensedViews, dispensedView, false);
            _isReady = true;
        }
    }

    private void OnDispensedViewRemoved(RealtimeSet<RealtimeRefModel> set, RealtimeRefModel refModel, bool remote)
    {
        if (refModel.viewRefRef.state != RefState.Resolved)
        {
            refModel.viewRefRef.didChange += (state, view) =>
            {
                if (state != RefState.Resolved) return;
                DestroyMagnetBall(refModel);
            };
            return;
        }

        DestroyMagnetBall(refModel);
    }

    private static void DestroyMagnetBall(RealtimeRefModel refModel)
    {
        if (refModel.viewRefRef.state != RefState.Resolved) return;
        if (refModel.viewRefRef.value == null) return;
        Realtime.Destroy(refModel.viewRefRef.value.gameObject);
    }


    private void OnDispensedViewAdded(RealtimeSet<RealtimeRefModel> set, RealtimeRefModel refModel, bool remote)
    {
        Debug.Log(
            $"added  {refModel.viewRefRef.value?.name} {refModel.dispensedByUserID}=={realtime.clientID}?{refModel.dispensedByUserID == realtime.clientID}  {refModel.viewRefRef.state}");
    }


    private void OnValidate()
    {
        if (clickMeToLogModelState)
        {
            clickMeToLogModelState = false;
            LogModelState();
        }
    }

    public void LogModelState()
    {
        // Debug.Log($"DispensedViews: {DispensedViewsCount}");
        foreach (var dispensedView in DispensedViews)
        {
            Debug.Log(
                $"  {dispensedView.viewRefRef.value?.name} {dispensedView.dispensedByUserID}  {dispensedView.viewRefRef.state}");
        }
    }
}