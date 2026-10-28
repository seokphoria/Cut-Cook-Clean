using UnityEngine;

public class StoveController : MonoBehaviour
{
    [SerializeField] private Animator flameAnimation;

    public bool FlameRunning { get; private set; }

    public void SetFlame(bool isOn)
    {
        FlameRunning = isOn;

        flameAnimation.SetBool("StoveOn", isOn);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonPressed();

            if (isOn)
            {
                AudioManager.Instance.StartStove();
            }
            else
            {
                AudioManager.Instance.StopStove();
            }
        }

        Debug.Log("Flame is: " + isOn);
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopStove();
        }
    }
}