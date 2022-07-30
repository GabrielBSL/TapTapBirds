using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup MainCanvasGroup;
    [SerializeField] private CanvasGroup TransitionCanvasGroup;
    [SerializeField] private float transitionDuration;

    public void LoadSceneByIndex(int index)
    {
        StartSceneTransition(index);
    }

    private void StartSceneTransition(int index)
    {
        MainCanvasGroup.interactable = false;
        TransitionCanvasGroup.gameObject.SetActive(true);
        AudioManager.Instance.PlayClip("swoosh");

        LeanTween.value(0, 1, transitionDuration)
            .setOnUpdate((float value) => {
                TransitionCanvasGroup.alpha = value;
            })
            .setOnComplete(() => {
                SceneManager.LoadScene(index);
            });
    }
}
