using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameOverScreen : MonoBehaviour
{
    public CanvasGroup group;
    public RectTransform content;
    public GameObject firstSelected;
    public float duration = 0.5f;

    void OnEnable()
    {
        group.alpha = 0f;
        StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        // lets a gamepad or keyboard press the button
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstSelected);

        float t = 0f;
        while (t < 1f)
        {
            // unscaled, because the game is paused
            t += Time.unscaledDeltaTime / duration;
            float eased = Mathf.SmoothStep(0f, 1f, t);
            group.alpha = eased;
            content.localScale = Vector3.one * Mathf.Lerp(1.3f, 1f, eased);
            yield return null;
        }
    }
}