using UnityEngine;

public class CTCPanel : MonoBehaviour
{
    public TrackSection[] trackSections;
    public Turnout[] turnouts;
    public Signal[] signals;

    // Example dispatcher control method
    public void SetSignalClear(string signalID)
    {
        var sig = System.Array.Find(signals, s => s.signalID == signalID);
        if (sig != null)
            sig.SetAspect(SignalAspect.Clear);
    }

    public void SetSignalStop(string signalID)
    {
        var sig = System.Array.Find(signals, s => s.signalID == signalID);
        if (sig != null)
            sig.SetAspect(SignalAspect.Stop);
    }
}
