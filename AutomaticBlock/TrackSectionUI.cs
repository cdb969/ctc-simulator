using UnityEngine;
using UnityEngine.UI;

public class TrackSectionUI : MonoBehaviour
{
    public string sectionID;
    public Image display;   // UI rectangle
    public Color emptyColor = Color.gray;
    public Color occupiedColor = Color.yellow;

    private bool isOccupied;

    public void SetOccupied(bool occupied)
    {
        isOccupied = occupied;
        if (display != null)
            display.color = occupied ? occupiedColor : emptyColor;
    }

    public bool IsOccupied() => isOccupied;
}
