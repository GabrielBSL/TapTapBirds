using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay")]
    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI outlinePointsText;
    [SerializeField] private GroundMovementEffector groundEffector;

    [Header("Pipe")]
    [SerializeField] private GameObject pipeObject;
    [SerializeField] private Vector2 heightLimits;
    [SerializeField] private float XSpawnPosition;
    [SerializeField] private float firstPipeTime;
    [SerializeField] private float timeBetweenPipes;

    [Header("MainCanvas")]
    [SerializeField] private CanvasGroup mainCanvasGroup;
    [SerializeField] private float timeToBecomeTransparent;

    [Header("Transition")]
    [SerializeField] private CanvasGroup transitionCanvasGroup;
    [SerializeField] private float transitionInDuration;
    [SerializeField] private float transitionOutDuration;

    [Header("Hit")]
    [SerializeField] private CanvasGroup hitCanvasGroup;
    [SerializeField] private float hitBlinkDuration;

    [Header("GameOver")]
    [SerializeField] private CanvasGroup gameOverCanvas;

    public event Action<bool> GameoverEvent;

    public int CurrentPoint { get; private set; }

    private bool gameStarted;
    private bool gameIsOver;

    private Coroutine pipeCoroutine;

    private void Awake()
    {
        if (!PlayerPrefs.HasKey("highscore"))
        {
            PlayerPrefs.SetInt("highscore", 0);
        }

        Instance = this;

        transitionCanvasGroup.gameObject.SetActive(true);
        hitCanvasGroup.gameObject.SetActive(false);

        LeanTween.value(1, 0, transitionInDuration)
            .setOnUpdate((float value) => {
                transitionCanvasGroup.alpha = value;
            })
            .setOnComplete(() => {
                transitionCanvasGroup.gameObject.SetActive(false);
            });
    }

    private IEnumerator PipeSpawnerEnumerator()
    {
        yield return new WaitForSeconds(firstPipeTime);

        while (true)
        {
            float pipeHeight = UnityEngine.Random.Range(heightLimits.y, heightLimits.x);

            Instantiate(pipeObject, new Vector2(XSpawnPosition, pipeHeight), Quaternion.identity);
            yield return new WaitForSeconds(timeBetweenPipes);
        }
    }

    private void OnEnable()
    {
        UITouchInteraction.Instance.TouchResponse += StartGameplay;
    }

    private void OnDisable()
    {

        UITouchInteraction.Instance.TouchResponse -= StartGameplay;
    }

    public void StartGameplay(bool value)
    {
        if (gameStarted)
        {
            return;
        }

        pipeCoroutine = StartCoroutine(PipeSpawnerEnumerator());
        gameStarted = true;

        LeanTween.value(1, 0, timeToBecomeTransparent)
            .setOnUpdate((float value) => {
                mainCanvasGroup.alpha = value;
            })
            .setOnComplete(() => {
                mainCanvasGroup.gameObject.SetActive(false);
            });
    }

    public void StartGameover()
    {
        if (gameIsOver)
        {
            return;
        }

        StopCoroutine(pipeCoroutine);
        GameoverEvent?.Invoke(true);
        gameIsOver = true;
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        hitCanvasGroup.gameObject.SetActive(true);
        groundEffector.Move = false;

        LeanTween.value(1, 0, hitBlinkDuration)
            .setEaseOutCubic()
            .setOnUpdate((float value) =>
            {
                hitCanvasGroup.alpha = value;
            })
            .setOnComplete(() => {
                 hitCanvasGroup.gameObject.SetActive(false);
             });

        yield return new WaitForSeconds(hitBlinkDuration);

        pointsText.gameObject.SetActive(false);
        outlinePointsText.gameObject.SetActive(false);
        gameOverCanvas.gameObject.SetActive(true);
    }

    public void AddPoint()
    {
        CurrentPoint++;

        pointsText.text = CurrentPoint.ToString();
        outlinePointsText.text = CurrentPoint.ToString();
    }

    public void RestartGame()
    {
        mainCanvasGroup.interactable = false;
        transitionCanvasGroup.gameObject.SetActive(true);
        AudioManager.Instance.PlayClip("swoosh");

        LeanTween.value(0, 1, transitionOutDuration)
            .setOnUpdate((float value) => {
                transitionCanvasGroup.alpha = value;
            })
            .setOnComplete(() => {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            });
    }
}
