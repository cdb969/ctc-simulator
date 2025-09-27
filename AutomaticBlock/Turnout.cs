using UnityEngine;
using UnityEngine.UI;

public enum TurnoutPosition { Straight, Diverging }

public class Turnout : MonoBehaviour
{
    public string turnoutID;
    public Button controlButton;
    public TurnoutPosition position = TurnoutPosition.Straight;

    private void Start()
    {
        if (controlButton != null)
            controlButton.onClick.AddListener(TogglePosition);
    }

    public void TogglePosition()
    {
        position = (position == TurnoutPosition.Straight)
            ? TurnoutPosition.Diverging
            : TurnoutPosition.Straight;

        Debug.Log($"Turnout {turnoutID} set to {position}");
    }
}
