using UnityEngine;

public class FlameZone : MonoBehaviour
{
    [SerializeField] private StoveController stoveController;

    private PotController currentPot;

    private void Update()
    {
        if (currentPot == null)
            return;

        if (stoveController == null ||
            !stoveController.FlameRunning)
        {
            currentPot.StopHeating();
            return;
        }

        currentPot.ApplyHeat(Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PotController pot =
            other.GetComponentInParent<PotController>();

        if (pot == null)
            return;

        currentPot = pot;

        Debug.Log("Pot entered flame zone");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PotController pot =
            other.GetComponentInParent<PotController>();

        if (pot == null)
            return;

        if (currentPot == pot)
        {
            currentPot.StopHeating();
            currentPot = null;

            Debug.Log("Pot left flame zone");
        }
    }
}