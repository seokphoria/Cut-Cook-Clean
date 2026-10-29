using UnityEngine;
using UnityEngine.InputSystem;

public class SceneInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private string sceneToLoad;

    public void Interact()
    {
        LoadTargetScene();
    }

    public void OnExit(InputValue value)
    {
        if (value.isPressed)
        {
            LoadTargetScene();
        }
    }

    private void LoadTargetScene()
    {
        Debug.Log("Loading scene: " + sceneToLoad);
        SceneTransition.Instance.LoadScene(sceneToLoad);
    }
}