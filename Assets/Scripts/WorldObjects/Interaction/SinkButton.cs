using UnityEngine;
using UnityEngine.EventSystems;

public class SinkButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    [SerializeField] private SinkController sinkController;

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("SINK BUTTON DOWN");

        sinkController.OnSinkButtonPressed();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("SINK BUTTON UP");

        sinkController.OnSinkButtonReleased();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerPress == gameObject)
        {
            Debug.Log("POINTER LEFT SINK BUTTON");

            sinkController.OnSinkButtonReleased();
        }
    }
}