
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AdminDashboardUI : MonoBehaviour
{
    [Header("Dashboard")]
    public Button questionsButton;
    public Button quotesButton;
    public Button addContentButton;
    public Button refreshButton;

    public TMP_Text contentTitle;
    public TMP_Text addButtonText;
    public TMP_Text statusText;

    [Header("Content List")]
    public Transform contentContainer;
    public AdminContentRow rowPrefab;
    public ScrollRect contentScrollRect;

    [Header("Content Editor")]
    public GameObject contentEditorOverlay;
    public TMP_Text editorTitle;
    public TMP_Text idLabel;
    public TMP_Text contentLabel;
    public TMP_Text detailsLabel;

    public TMP_InputField idInput;
    public TMP_InputField contentInput;
    public TMP_InputField detailsInput;

    public Toggle openingQuestionToggle;
    public Button saveButton;
    public Button cancelButton;

    [Header("Delete Confirmation")]
    public GameObject deleteConfirmationOverlay;
    public TMP_Text confirmationText;
    public Button confirmDeleteButton;
    public Button cancelDeleteButton;

    private List<AdminContentData> questions =
        new List<AdminContentData>();

    private List<AdminContentData> quotes =
        new List<AdminContentData>();

    private bool showingQuestions = true;

    private AdminContentData editingItem;
    private AdminContentData deletingItem;

    private List<AdminContentData> CurrentList
    {
        get
        {
            return showingQuestions ? questions : quotes;
        }
    }

    private void Start()
    {
        questionsButton.onClick.AddListener(ShowQuestions);
        quotesButton.onClick.AddListener(ShowQuotes);
        addContentButton.onClick.AddListener(OpenAddEditor);
        refreshButton.onClick.AddListener(RefreshContent);

        saveButton.onClick.AddListener(SaveContent);
        cancelButton.onClick.AddListener(CloseEditor);

        confirmDeleteButton.onClick.AddListener(DeleteContent);
        cancelDeleteButton.onClick.AddListener(CloseDeletePopup);

        contentEditorOverlay.SetActive(false);
        deleteConfirmationOverlay.SetActive(false);

        LoadContent();
        ShowQuestions();
    }

    private readonly AdminContentFiles files = new AdminContentFiles();

    private void LoadContent()
    {
        questions.Clear();
        quotes.Clear();
        if (!files.TryLoad(out string problem))
        {
            statusText.text = problem;
            return;
        }
        foreach (QuestionDefinition q in files.Store.Bank.questions)
            questions.Add(new AdminContentData
            {
                id = q.questionId,
                text = q.questionText,
                details = string.Join(", ", q.topicTags),
                isOpeningQuestion = q.isOpeningQuestion
            });
        foreach (QuoteDefinition q in files.Store.Quotes)
            quotes.Add(new AdminContentData { id = q.quoteId, text = q.quoteText, details = q.quotefrom });
    }

    public void ShowQuestions()
    {
        showingQuestions = true;

        contentTitle.text = "Manage Questions";
        addButtonText.text = "+ Add Question";

        RefreshContent();
    }

    public void ShowQuotes()
    {
        showingQuestions = false;

        contentTitle.text = "Manage Quotes";
        addButtonText.text = "+ Add Quote";

        RefreshContent();
    }

    public void RefreshContent()
    {
        foreach (Transform child in contentContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (AdminContentData item in CurrentList)
        {
            AdminContentRow row =
                Instantiate(rowPrefab, contentContainer);

            row.Setup(item, OpenEditEditor, OpenDeletePopup);
        }

        string contentType =
            showingQuestions ? "questions" : "quotes";

        statusText.text =
            "Showing " + CurrentList.Count + " " + contentType;

        Canvas.ForceUpdateCanvases();

        if (contentScrollRect != null)
        {
            contentScrollRect.StopMovement();
            contentScrollRect.verticalNormalizedPosition = 1f;
        }
    }

    private void ConfigureEditorLabels()
    {
        idLabel.text =
            showingQuestions ? "Question ID" : "Quote ID";

        contentLabel.text =
            showingQuestions ? "Question Text" : "Quote Text";

        detailsLabel.text =
            showingQuestions ? "Topic Tags" : "Attribution";

        openingQuestionToggle.gameObject.SetActive(
            showingQuestions);
    }

    public void OpenAddEditor()
    {
        editingItem = null;

        ConfigureEditorLabels();

        editorTitle.text =
            showingQuestions ? "Add Question" : "Add Quote";

        // Question IDs are numbered automatically; quote IDs are typed.
        idInput.interactable = !showingQuestions;

        idInput.text = showingQuestions ? files.Store.NextQuestionId() : "";
        contentInput.text = "";
        detailsInput.text = "";
        openingQuestionToggle.isOn = false;

        contentEditorOverlay.SetActive(true);
    }

    public void OpenEditEditor(AdminContentData item)
    {
        editingItem = item;

        ConfigureEditorLabels();

        editorTitle.text =
            showingQuestions ? "Edit Question" : "Edit Quote";

        idInput.text = item.id;
        contentInput.text = item.text;
        detailsInput.text = item.details;

        openingQuestionToggle.isOn =
            item.isOpeningQuestion;

        idInput.interactable = false;

        contentEditorOverlay.SetActive(true);
    }

    public void SaveContent()
    {
        string id = idInput.text.Trim();
        string text = contentInput.text.Trim();
        string details = detailsInput.text.Trim();

        if (string.IsNullOrWhiteSpace(id) ||
            string.IsNullOrWhiteSpace(text))
        {
            editorTitle.text = "ID and text are required";
            return;
        }

        bool opening = showingQuestions && openingQuestionToggle.isOn;
        string error;
        bool saved;

        if (showingQuestions)
            saved = editingItem == null
                ? files.Store.AddQuestion(text, details.Split(','), opening, out error)
                : files.Store.EditQuestion(editingItem.id, text, details.Split(','), opening, out error);
        else
            saved = editingItem == null
                ? files.Store.AddQuote(id, text, details, out error)
                : files.Store.EditQuote(editingItem.id, text, details, out error);

        if (!saved || !files.TrySave(out error))
        {
            editorTitle.text = error;
            return;
        }

        CloseEditor();
        LoadContent();
        RefreshContent();

        statusText.text = "Saved";
    }

    public void CloseEditor()
    {
        contentEditorOverlay.SetActive(false);
        editingItem = null;
    }

    public void OpenDeletePopup(AdminContentData item)
    {
        deletingItem = item;

        confirmationText.text =
            "Are you sure you want to delete this content?\n\n"
            + item.id + "\n\n"
            + item.text;

        deleteConfirmationOverlay.SetActive(true);
    }

    public void DeleteContent()
    {
        if (deletingItem == null)
        {
            return;
        }

        string error;
        bool deleted = showingQuestions
            ? files.Store.DeleteQuestion(deletingItem.id, out error)
            : files.DeleteQuote(deletingItem.id, out error);
        if (deleted) deleted = files.TrySave(out error);

        CloseDeletePopup();
        LoadContent();
        RefreshContent();

        statusText.text = deleted ? "Deleted" : error;
    }

    public void CloseDeletePopup()
    {
        deleteConfirmationOverlay.SetActive(false);
        deletingItem = null;
    }
}

