using UnityEngine;
using UnityEngine.Timeline;

public class TrackSection : MonoBehaviour
{
    public string sectionID;
    public bool isOccupied;
    public Signal entrySignal;
    public Signal exitSignal;

    public void SetOccupied(bool occupied)
    {
        isOccupied = occupied;
        UpdateSignals();
    }

    private void UpdateSignals()
    {
        if (entrySignal != null)
            entrySignal.SetAspect(isOccupied ? SignalAspect.Stop : SignalAspect.Clear);

        if (exitSignal != null)
            exitSignal.SetAspect(isOccupied ? SignalAspect.Stop : SignalAspect.Clear);
    }
}
