using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//changing the file to essentially let reflectionmanager choose the questions, quotes, reflections, and decide what’s next
//this files only job is to display content and send submissions to reflectionmanager

public class ReflectionUIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject reflectionPanel;
    public TMP_Text reflectionQuestionText;
    public TMP_InputField reflectionInputField;
    public TMP_Text statusText; //loading/error message.
    public Button submitButton;
    private Button saveButton;
    [Header("Player")]
    public PlayerController playerController;

    public event Action<string> ResponseSubmitted;
    // PBI 10: raised when the player asks to save what they have typed so far.
    public event Action<string> DraftSaveRequested;

    private bool isOpen;

    // True while the reflection panel is showing (used by tests).
    public bool IsOpen => isOpen;
    private bool isBusy;// set to true when the game is saving/loading something
    private float previousTimeScale;//restores the previous game speed
  

    private void Awake()
    {
        BuildMissingControls();
        FitQuestionText();
        reflectionPanel.SetActive(false);
    }

    // Long AI feedback used to be cut off below the box. Shrink the text to fit instead;
    // short questions keep the size set in the scene.
    private void FitQuestionText()
    {
        TMP_Text text = reflectionQuestionText;
        if (text == null) return;

        text.fontSizeMax = text.fontSize;
        text.fontSizeMin = 12f;
        text.enableAutoSizing = true;

        ScrollRect scroll = text.GetComponentInParent<ScrollRect>(true);
        if (scroll == null || scroll.content == null) return;

        foreach (ContentSizeFitter fitter in scroll.GetComponentsInChildren<ContentSizeFitter>(true))
            fitter.enabled = false;
        foreach (RectTransform rect in new[] { scroll.content, text.rectTransform })
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        scroll.vertical = false;
        if (scroll.verticalScrollbar != null)
            scroll.verticalScrollbar.gameObject.SetActive(false);
    }

    private const string SaveDraftName = "SaveDraftButton";

    public TMP_Text StatusText => statusText;

    // The Gameplay scene has no status line or Save Draft button, so make them from
    // what is there. Anything assigned in the Inspector is used instead.
    private void BuildMissingControls()
    {
        if (submitButton == null) return;
        RectTransform submit = (RectTransform)submitButton.transform;

        if (statusText == null)
        {
            var status = new GameObject("StatusText", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            RectTransform rect = status.rectTransform;
            rect.SetParent(submit.parent, false);
            rect.anchorMin = submit.anchorMin;
            rect.anchorMax = submit.anchorMax;
            rect.sizeDelta = new Vector2(Mathf.Max(600f, submit.rect.width * 3f), 40f);
            rect.anchoredPosition = submit.anchoredPosition + new Vector2(0f, submit.rect.height * 0.5f + 28f);
            status.alignment = TextAlignmentOptions.Center;
            status.fontSize = 24f;
            status.color = new Color(0.75f, 0.1f, 0.1f);
            status.raycastTarget = false;
            statusText = status;
        }

        if (submit.parent.Find(SaveDraftName) == null)
        {
            Button save = Instantiate(submitButton, submit.parent);
            save.name = SaveDraftName;
            save.onClick = new Button.ButtonClickedEvent(); // drop the copied Submit action
            save.onClick.AddListener(SaveDraft);
            TMP_Text label = save.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = "Save Draft";
            ((RectTransform)save.transform).anchoredPosition =
                submit.anchoredPosition - new Vector2(submit.rect.width + 20f, 0f);
            saveButton = save;
        }
    }

    public void ShowReflection(string prompt, string savedAnswer = "")//added savedanswer to save players answer, just incase we want to allow users to repopen questions
    {
        if (!isOpen)
        {
            previousTimeScale = Time.timeScale;//making sure speed of game is preserved

            // Disable player movement while answering
            if (playerController != null)
            {
                playerController.enabled = false;
            }
            // Pause gameplay
            isOpen = true;
            Time.timeScale = 0f;
        }

     
        reflectionQuestionText.text = prompt;
        reflectionInputField.text = savedAnswer;
        reflectionPanel.SetActive(true);

        if (statusText != null)
            statusText.text = "";

        reflectionInputField.Select();
        reflectionInputField.ActivateInputField();
    }
	public void ShowError(string message)
{
    if (statusText != null)
        statusText.text = message;

    Debug.LogWarning(message);
}


    public void ShowFeedback(CheckpointCycleVars cycle)//showing AI feedback, for now, we use dummy variables for testing
    {
        string prompt =
            cycle.AIResponse +
            "\n\n\"" + cycle.quoteText + "\"" +
            "\n— " + cycle.quoteAttribution +
            "\n\nWhat are your thoughts on this response and quote?";

        ShowReflection(prompt, cycle.playerReflectionText);
    }

    // Connect the Submit button's On Click to this method, bc nothing is currently attached there to my knowledge
    public void SubmitReflection()
    {
        if (!isOpen || isBusy)
            return;

        // PBI 6 (Soni): validate the answer before it goes to ReflectionManager.
        // Trims spaces, rejects empty / punctuation-only / over-500-character answers.
        if (!ResponseValidator.Validate(reflectionInputField.text, out string response, out string error))
        {
            ShowError(error);
            return;
        }

        ResponseSubmitted?.Invoke(response);

        //main change from amber's file- ReflectionUImanager does not handle restoring gameplay or resuming the game, reflection manager decides that
    }

    // PBI 10 (Soni): manual save. Connect a Save Draft button's On Click to this method.
    // F5 also works while the panel is open.
    public void SaveDraft()
    {
        if (!isOpen || isBusy)
            return;

        DraftSaveRequested?.Invoke(reflectionInputField.text);
    }

    public void ShowNotice(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    private void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.F5))
            SaveDraft();
    }

    public void SetBusy(bool busy)
    {
        isBusy = busy;
        reflectionInputField.interactable = !busy;

        if (submitButton != null)
            submitButton.interactable = !busy;
        if (saveButton != null)
            saveButton.interactable = !busy;

        if (statusText != null)
            statusText.text = busy ? "Saving..." : "";
    }
    public void CloseReflection()//reflection manager will call this
{
    RestoreGameplay();
    reflectionPanel.SetActive(false);
}

private void RestoreGameplay()
{
    if (!isOpen)
        return;

    isOpen = false;
    Time.timeScale = previousTimeScale;

    if (playerController != null)
        playerController.enabled = true;
}
   

    private void OnDisable()
    {
        RestoreGameplay();
    }
}

