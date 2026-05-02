using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text idlePromptText;
    [SerializeField] private CanvasGroup idlePromptCanvasGroup;

    [Header("Layout")]
    [SerializeField] private float subtitleBottomMargin = 24f;
    [SerializeField] private float subtitleHorizontalPadding = 32f;

    [Header("Timing")]
    [SerializeField] private float idlePromptDelay = 5f;
    [SerializeField] private float idleFadeDuration = 0.35f;

    private readonly Queue<string> pendingLines = new Queue<string>();
    private Action onDialogueFinished;
    private float idleTimer;
    private bool isDialogueActive;

    private void Awake()
    {
        //ApplyBottomSubtitleLayout();

        if (idlePromptText != null && string.IsNullOrWhiteSpace(idlePromptText.text))
        {
            idlePromptText.text = "İlerlemek için tıklayın";
        }

        SetIdlePromptVisible(false, true);
        SetDialogueText(string.Empty);
    }

    private void Update()
    {
        if (!isDialogueActive)
        {
            return;
        }

        idleTimer += Time.deltaTime;

        if (idleTimer >= idlePromptDelay)
        {
            SetIdlePromptVisible(true, false);
        }
        else
        {
            SetIdlePromptVisible(false, false);
        }
    }

    public void StartDialogue(IEnumerable<string> lines, Action onFinished)
    {
        pendingLines.Clear();
        onDialogueFinished = onFinished;

        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                pendingLines.Enqueue(line);
            }
        }

        if (pendingLines.Count == 0)
        {
            SetDialogueText(string.Empty);
            SetIdlePromptVisible(false, true);
            isDialogueActive = false;
            onDialogueFinished?.Invoke();
            onDialogueFinished = null;
            return;
        }

        isDialogueActive = true;
        ShowNextLine();
    }

    public void ShowSingleLine(string line, Action onFinished)
    {
        StartDialogue(new[] { line }, onFinished);
    }

    public bool OnGlobalAdvanceClick()
    {
        if (!isDialogueActive)
        {
            return false;
        }

        ShowNextLine();
        return true;
    }

    public void MarkInteraction()
    {
        idleTimer = 0f;
        SetIdlePromptVisible(false, false);
    }

    private void ShowNextLine()
    {
        MarkInteraction();

        if (pendingLines.Count > 0)
        {
            SetDialogueText(pendingLines.Dequeue());
            return;
        }

        SetDialogueText(string.Empty);
        isDialogueActive = false;
        SetIdlePromptVisible(false, true);

        Action callback = onDialogueFinished;
        onDialogueFinished = null;
        callback?.Invoke();
    }

    private void SetDialogueText(string text)
    {
        if (dialogueText == null)
        {
            return;
        }

        dialogueText.text = text;
        dialogueText.gameObject.SetActive(!string.IsNullOrWhiteSpace(text));
    }

    private void SetIdlePromptVisible(bool visible, bool immediate)
    {
        if (idlePromptCanvasGroup == null)
        {
            return;
        }

        float target = visible ? 1f : 0f;
        float speed = immediate || idleFadeDuration <= 0f ? 1000f : Time.deltaTime / idleFadeDuration;
        idlePromptCanvasGroup.alpha = Mathf.MoveTowards(idlePromptCanvasGroup.alpha, target, speed);
        idlePromptCanvasGroup.interactable = false;
        idlePromptCanvasGroup.blocksRaycasts = false;
    }

    private void ApplyBottomSubtitleLayout()
    {
        if (dialogueText != null)
        {
            RectTransform subtitleRect = dialogueText.rectTransform;
            subtitleRect.anchorMin = new Vector2(0f, 0f);
            subtitleRect.anchorMax = new Vector2(1f, 0f);
            subtitleRect.pivot = new Vector2(0.5f, 0f);
            subtitleRect.anchoredPosition = new Vector2(0f, subtitleBottomMargin);
            subtitleRect.offsetMin = new Vector2(subtitleHorizontalPadding, subtitleRect.offsetMin.y);
            subtitleRect.offsetMax = new Vector2(-subtitleHorizontalPadding, subtitleRect.offsetMax.y);
            dialogueText.alignment = TextAlignmentOptions.Center;
            dialogueText.enableWordWrapping = true;
        }

        if (idlePromptText != null)
        {
            RectTransform promptRect = idlePromptText.rectTransform;
            promptRect.anchorMin = new Vector2(0f, 0f);
            promptRect.anchorMax = new Vector2(1f, 0f);
            promptRect.pivot = new Vector2(0.5f, 0f);
            promptRect.anchoredPosition = new Vector2(0f, 6f);
            promptRect.offsetMin = new Vector2(subtitleHorizontalPadding, promptRect.offsetMin.y);
            promptRect.offsetMax = new Vector2(-subtitleHorizontalPadding, promptRect.offsetMax.y);
            idlePromptText.alignment = TextAlignmentOptions.Center;
        }
    }
}