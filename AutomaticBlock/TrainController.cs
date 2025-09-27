using UnityEngine;

public class TrainController : MonoBehaviour
{
    public TrackSectionUI[] route;  // ordered list of sections
    public float dwellTime = 2f;    // seconds per section
    private int currentIndex = -1;

    private void Start()
    {
        MoveNext();
    }

    private void MoveNext()
    {
        if (currentIndex >= 0)
            route[currentIndex].SetOccupied(false);

        currentIndex++;
        if (currentIndex < route.Length)
        {
            route[currentIndex].SetOccupied(true);
            Invoke(nameof(MoveNext), dwellTime);
        }
        else
        {
            Debug.Log("Train reached end of route.");
        }
    }
}
