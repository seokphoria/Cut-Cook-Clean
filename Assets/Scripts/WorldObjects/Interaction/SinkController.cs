using UnityEngine;

public class SinkController : MonoBehaviour
{
    [SerializeField] private Animator waterAnimator;
    [SerializeField] private Collider2D waterZone;

    private void Start()
    {
        waterZone.enabled = false;
    }

    public void OnSinkButtonPressed()
    {
        Debug.Log("Sink button pressed");
        waterAnimator.SetBool("IsButtonPressed", true);
    }

    public void OnSinkButtonReleased()
    {
        Debug.Log("Sink button released");
        waterAnimator.SetBool("IsButtonPressed", false);

        waterZone.enabled = false;
    }

    public void EnableWaterZone()
    {
        Debug.Log("Water zone ENABLED");
        waterZone.enabled = true;
    }
}