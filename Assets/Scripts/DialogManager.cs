using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Ink.Runtime;

// by il grandissimo prof. Luca Villanini (1h37m M7S1G4)
public class DialogManager : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] TMP_Text dialogueText;
    [SerializeField] Button[] myButtons;

    //[SerializeField] GameObject playerFrame;
    //[SerializeField] GameObject npcFrame;
    //[SerializeField] TMP_Text playerName;
    //[SerializeField] TMP_Text npcName;

    Story story;
    bool dialogueActive;

    public static DialogManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        Hide();
    }

    // Update is called once per frame
    void Update()
    {
        if (dialogueActive && story.canContinue && Input.GetKeyDown(KeyCode.Space))
        {
            ShowNextLine();
        }
        else if (dialogueActive && !story.canContinue && Input.GetKeyDown(KeyCode.Space))
        {
            Hide();
            dialogueActive = false;
        }
    }

    public void StartDialogue(TextAsset dialogue)
    {
        story = new Story(dialogue.text);
        Show();
        ShowNextLine();
        dialogueActive = true;
    }

    private void ShowNextLine()
    {
        if (story.canContinue)
        {
            string text = story.Continue();
            //HandleTags();
            dialogueText.SetText(text);

            if (story.currentChoices.Count == 0)
            {
                HideButtons();
            }
            else
            {
                ShowButtons();
            }
        }
        else
        {
            dialogueText.SetText("");
            HideButtons();
        }
    }

    //private void HandleTags()
    //{

    //}

    private void ShowButtons()
    {
        for (int i = 0; i < myButtons.Length; i++)
        {
            var button = myButtons[i];
            button.onClick.RemoveAllListeners(); // rimuove solo quelli tramite script, quelli OnClick RESTANO
            button.gameObject.SetActive(i < story.currentChoices.Count);
            if (i < story.currentChoices.Count)
            {
                var choice = story.currentChoices[i];
                button.GetComponentInChildren<TMP_Text>().SetText(choice.text);
                button.onClick.AddListener(() =>
                {
                    story.ChooseChoiceIndex(choice.index);
                    ShowNextLine();
                });
            }
        }
    }

    private void HideButtons()
    {
        foreach (var button in myButtons)
        {
            button.gameObject.SetActive(false);
        }
    }

    public void Show()
    {
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
    }
    public void Hide()
    {
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }
}
