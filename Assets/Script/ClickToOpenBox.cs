using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class ClickToOpenBox : MonoBehaviour
{
    [Header("Click Settings")]
    public int clicksToOpen = 5;
    public int clickCount = 0;
    private bool isOpening = false;

    [Header("Objects")]
    public GameObject boxClosed;
    public GameObject boxOpen;

    [Header("Fade UI (CanvasGroup)")]
    public CanvasGroup fadeGroup;
    public float fadeOutDuration = 0.5f;
    public float fadeInDuration = 0.5f;
    public float holdBlackTime = 0.1f;

    [Header("Progress UI")]
    public Slider clickSlider;          // kéo ClickSlider vào đây
    public TMP_Text clickText;          // kéo ClickText vào đây (có thể để trống)
    public bool hideWhenComplete = true;

    private void Start()
    {
        clicksToOpen=LunaManager.ins.numberClickToWin;
        InitProgressUI();
        UpdateProgressUI();
    }

    private void InitProgressUI()
    {
        if (clickSlider != null)
        {
            clickSlider.minValue = 0;
            clickSlider.maxValue = clicksToOpen;
            clickSlider.value = 0;
        }
    }

    private void UpdateProgressUI()
    {
        boxClosed.GetComponent<DOTweenAnimation>().DORestart();
        if (clickSlider != null)
            clickSlider.value = Mathf.Clamp(clickCount, 0, clicksToOpen);

        if (clickText != null)
            clickText.text = $"{Mathf.Clamp(clickCount, 0, clicksToOpen)}/{clicksToOpen}";
    }

    private void OnMouseDown()
    {
        if (isOpening) return;

        clickCount++;
        UpdateProgressUI();
        AudioManager.ins.PlaySoundClick();
        if (clickCount >= clicksToOpen)
        {
            if (hideWhenComplete)
            {
                if (clickSlider != null) clickSlider.gameObject.SetActive(false);
                if (clickText != null) clickText.gameObject.SetActive(false);
            }

            OpenSequence();
        }
    }

    private void OpenSequence()
    {
        if (fadeGroup == null || boxOpen == null || boxClosed == null)
        {
            Debug.LogError("Thiếu reference! Kéo thả boxOpen/boxClosed/fadeGroup vào Inspector.");
            return;
        }

        isOpening = true;

        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = true;

        Sequence seq = DOTween.Sequence();
        seq.Append(fadeGroup.DOFade(1f, fadeOutDuration));
        seq.AppendInterval(holdBlackTime);
        seq.AppendCallback(() =>
        {
            boxClosed.SetActive(false);
            boxOpen.SetActive(true);
        });
        seq.Append(fadeGroup.DOFade(0f, fadeInDuration));
        seq.OnComplete(() =>
        {
            LunaManager.ins.ShowEndCard();
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;
        });
    }
}
