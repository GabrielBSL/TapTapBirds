using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameoverPanelManager : MonoBehaviour
{
    [Header("ScoreTexts")]
    [SerializeField] private TextMeshProUGUI finalCurrentScoreText;
    [SerializeField] private TextMeshProUGUI HighscoreText;

    [Header("GameoverText")]
    [SerializeField] private RectTransform gameoverTextTransform;
    [SerializeField] private float textAnimationDuration;
    [SerializeField] private float upwardDistance;
    [SerializeField] private float durationToGameoverPanel;

    [Header("GameoverPanel")]
    [SerializeField] private RectTransform gameoverPanelTransform;
    [SerializeField] private float panelAnimationDuration;
    [SerializeField] private float durationToScoreAnimation;
    [SerializeField] private float scoreAnimationDuration;

    [Header("GameoverButtons")]
    [SerializeField] private GameObject buttons;

    private bool triggered;

    private void OnEnable()
    {
        gameoverTextTransform.gameObject.SetActive(false);
        gameoverPanelTransform.gameObject.SetActive(false);
        buttons.SetActive(false);

        if (triggered)
        {
            return;
        }
        triggered = true;
        StartCoroutine(GameoverPanelAnimationSequence());
    }

    IEnumerator GameoverPanelAnimationSequence()
    {
        gameoverTextTransform.TryGetComponent(out Image gameoverTextImage);
        gameoverTextTransform.gameObject.SetActive(true);

        LeanTween.value(0, 1, textAnimationDuration)
            .setOnUpdate((float value) =>
            {
                gameoverTextImage.color = new Color(1, 1, 1, value);
            });

        gameoverTextTransform.LeanMoveLocalY(gameoverTextTransform.localPosition.y + upwardDistance, textAnimationDuration / 2)
            .setEaseOutCubic()
            .setOnComplete(() => {
                gameoverTextTransform.LeanMoveLocalY(gameoverTextTransform.localPosition.y - upwardDistance, textAnimationDuration / 2)
               .setEaseInCubic();
            });

        yield return new WaitForSeconds(durationToGameoverPanel);

        var initialPanelPositionY = gameoverPanelTransform.anchoredPosition.y;
        gameoverPanelTransform.anchoredPosition = new Vector2(gameoverPanelTransform.anchoredPosition.x, -GetComponent<RectTransform>().rect.height);
        gameoverPanelTransform.gameObject.SetActive(true);

        gameoverPanelTransform.LeanMoveLocalY(initialPanelPositionY, panelAnimationDuration)
            .setEaseOutQuint();


        yield return new WaitForSeconds(panelAnimationDuration);

        /*
         * 
         * Neste trecho será feita a animação da pontuação do jogo, onde, por um breve período de tempo, o texto da pontuação final vai sendo constantemente atualizada até chegar ao score final
         * 
         */

        yield return new WaitForSeconds(scoreAnimationDuration);

        buttons.SetActive(true);
    }
}
