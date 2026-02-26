using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _quitButton;

    [SerializeField] private float _animationDuration = 0.3f;
    [SerializeField] private float _panelStartScale = 0.3f;
    [SerializeField] private float _buttonDelay = 0.05f;
    [SerializeField] private AnimationCurve _animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _hoverColor = new Color (0.9f, 0.9f, 1f,1f);
    [SerializeField] private Color _pressedColor = new Color (0.7f, 0.7f, 0.7f,1f);

    private bool isPaused = false;
    private Vector3 originalPanelScale;
    private CanvasGroup panelCanvasGroup;
    private Image panelBackground;
    private Button[] menuButtons;


    private void Start()
    {
        InitializeComponents();
        SetupButtons();
        HidePannelImmediately();
    }

    private void InitializeComponents()
    {
        panelCanvasGroup = _pausePanel.GetComponent<CanvasGroup>();
        if (panelCanvasGroup == null)
        {
            panelCanvasGroup = _pausePanel.AddComponent<CanvasGroup>();
        }

        originalPanelScale = _pausePanel.transform.localScale;
        menuButtons = new Button[] { _resumeButton, _settingsButton, _quitButton };
        panelBackground = _pausePanel.GetComponent<Image>();
    }

    private void SetupButtons()
    {
        _pauseButton.onClick.AddListener(PauseGame);
        _resumeButton.onClick.AddListener(ResumeGame);

        foreach (Button button in menuButtons)
        {
            AddButtonEffects(button);
        }
    }

    private void AddButtonEffects(Button button)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = _normalColor;
        colors.highlightedColor = _hoverColor;
        colors.pressedColor = _pressedColor;
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        var buttonImage = button.GetComponent<Image>();
        if (buttonImage != null)
        {
            var hoverEffect = button.gameObject.AddComponent<ButtonHoverEffect>();
            hoverEffect.SetTargetImage(buttonImage);
        }
    }

    private void HidePannelImmediately()
    {
        _pausePanel.SetActive(false);
        panelCanvasGroup.alpha = 0f;
    }

    private void PauseGame()
    {
        if (isPaused)
        {
            return;
        }

        isPaused = true;
        Time.timeScale = 0f;
        _pausePanel.SetActive(true);
        StartCoroutine(AnimatePanelShow());
    }    
    
    private void ResumeGame()
    {
        if (isPaused)
        {
            return;
        }

        StartCoroutine(AnimatePanelHide(() =>
        {
            isPaused = false;
            Time.timeScale = 1f;
            _pausePanel.SetActive(false);
        }));
    }

    IEnumerator AnimatePanelShow()
    {
        _pausePanel.transform.localScale = Vector3.one * _panelStartScale;
        panelCanvasGroup.alpha = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < _animationDuration)
        {
            float t  = elapsedTime / _animationDuration;
            float curveValue = _animationCurve.Evaluate(t);

            _pausePanel.transform.localScale = Vector3.Lerp(
                Vector3.one * _panelStartScale,
                originalPanelScale,
                curveValue
            );

            panelCanvasGroup.alpha = Mathf.Lerp(0f, 1f, curveValue);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        _pausePanel.transform.localScale = originalPanelScale;
        panelCanvasGroup.alpha = 1f;

        yield return StartCoroutine(AnimateButtonsShow());
    }

    IEnumerator AnimatePanelHide(System.Action onComplete)
    {
        float elapsedTime = 0f;
        while (elapsedTime < _animationDuration)
        {
            float t  = elapsedTime / _animationDuration;
            float curveValue = _animationCurve.Evaluate(t);

            _pausePanel.transform.localScale = Vector3.Lerp(
                originalPanelScale,
                Vector3.one * _panelStartScale,
                curveValue
            );

            panelCanvasGroup.alpha = Mathf.Lerp(1f, 0f, curveValue);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
        onComplete?.Invoke();
    }

    IEnumerator AnimateButtonsShow()
    {
        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] != null)
            {
                Button button = menuButtons[i];
                Vector3 originalScale = button.transform.localScale;
                button.transform.localScale = Vector3.zero;

                float elapsedTime = 0f;
                float buttonAnimationTime = _animationDuration / 2;
                
                while (elapsedTime < buttonAnimationTime)
                {
                    float t = elapsedTime / buttonAnimationTime;
                    button.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, _animationCurve.Evaluate(t));

                    elapsedTime += Time.unscaledDeltaTime;
                    yield return null;
                }

                button.transform.localScale = originalScale;
                yield return new WaitForSecondsRealtime(_buttonDelay);
            }
        }
    }

    private void OnDestroy()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
        }
    }
}
