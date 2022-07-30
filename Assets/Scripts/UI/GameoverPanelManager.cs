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

    [Header("Medals")]
    [SerializeField] private Image medalImage;
    [SerializeField] private List<Sprite> medals = new List<Sprite>();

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
        HighscoreText.text = PlayerPrefs.GetInt("highscore").ToString();

        gameoverTextTransform.TryGetComponent(out Image gameoverTextImage);
        gameoverTextTransform.gameObject.SetActive(true);

        AudioManager.Instance.PlayClip("swoosh");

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

        AudioManager.Instance.PlayClip("swoosh");

        var initialPanelPositionY = gameoverPanelTransform.anchoredPosition.y;
        gameoverPanelTransform.anchoredPosition = new Vector2(gameoverPanelTransform.anchoredPosition.x, -GetComponent<RectTransform>().rect.height);
        gameoverPanelTransform.gameObject.SetActive(true);

        gameoverPanelTransform.LeanMoveLocalY(initialPanelPositionY, panelAnimationDuration)
            .setEaseOutQuint();


        yield return new WaitForSeconds(panelAnimationDuration);

        LeanTween.value(0, GameManager.Instance.CurrentPoint, durationToScoreAnimation)
            .setOnUpdate((float value) =>
            {
                finalCurrentScoreText.text = Mathf.RoundToInt(value).ToString();
            })
            .setOnComplete(() =>
            {
                finalCurrentScoreText.text = GameManager.Instance.CurrentPoint.ToString();

                if (GameManager.Instance.CurrentPoint > PlayerPrefs.GetInt("highscore"))
                {
                    PlayerPrefs.SetInt("highscore", GameManager.Instance.CurrentPoint);
                    HighscoreText.text = GameManager.Instance.CurrentPoint.ToString();
                }
            });

        yield return new WaitForSeconds(scoreAnimationDuration);

        if(GameManager.Instance.CurrentPoint >= 10)
        {
            medalImage.gameObject.SetActive(true);
            medalImage.sprite = medals[Mathf.FloorToInt(Mathf.Min(GameManager.Instance.CurrentPoint, 40) / 10) - 1];
        }

        buttons.SetActive(true);
    }
}
