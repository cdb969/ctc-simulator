using UnityEngine;
using UnityEngine.UI;

public enum SignalAspect { Stop, Clear }

public class Signal : MonoBehaviour
{
    public string signalID;
    public Image signalLight;
    public Color stopColor = Color.red;
    public Color clearColor = Color.green;

    private SignalAspect currentAspect = SignalAspect.Stop;

    public void SetAspect(SignalAspect aspect)
    {
        currentAspect = aspect;
        if (signalLight != null)
            signalLight.color = (aspect == SignalAspect.Stop) ? stopColor : clearColor;
    }

    public SignalAspect GetAspect() => currentAspect;
}
