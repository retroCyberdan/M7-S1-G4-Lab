using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public TextMeshProUGUI questionText;
    public TextMeshProUGUI answerText1;
    public TextMeshProUGUI answerText2;
    public Button answerButton1;
    public Button answerButton2;

    public GameObject dialoguePanel;

    private Story currentStory;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        dialoguePanel.SetActive(false);
    }

    public void SetDialogue(string question, string answer1, string answer2)
    {
        questionText.text = question;
        answerText1.text = answer1;
        answerText2.text = answer2;
    }

    public void StartDialogue(TextAsset textAsset)
    {
        currentStory = new Story(textAsset.text);
        dialoguePanel.SetActive(true);
        answerButton1.gameObject.SetActive(true);
        answerButton2.gameObject.SetActive(true);
        ShowDialogueLine();
    }

    private void ShowDialogueLine()
    {
        while (currentStory.canContinue)
        {
            string text = currentStory.Continue();
            SetDialogue(text, currentStory.currentChoices[0].text, currentStory.currentChoices[1].text);
        }
    }

    public void ChoseOne()
    {
        currentStory.ChooseChoiceIndex(0);
        ShowDialogueLine();
    }

    public void ChoseTwo()
    {
        currentStory.ChooseChoiceIndex(1);
        questionText.text = currentStory.Continue();
        answerButton1.gameObject.SetActive(false);
        answerButton2.gameObject.SetActive(false);
    }

    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}

// solitamente un Dialogue manager, essendo solo uno in tutto il gioco, viene fatto come singleton
// in questo modo possiamo passargli un testo da mandare alla UI senza dover fare riferimenti incrociati
//
// solitamente è figlio di un object vuoto MANAGERS che contiene tutti i manager del gioco
//
// solitamente conviene avere un Dialogue manager che gestisce il testo e un UI Dialogue manager che gestisce la sua UI,
// ma per questa volta non ci complichiamo la vita e faremo tutto insieme ;D
//
// nel metodo StartDialogue() dobbiamo passare per forza un file .ink, che sarà la variabile di tipo Story (InkRuntime)
//
// tramite new Story(textAsset.text) posiamo leggere tutto il contenuto del nostro JSON di INK (quante scelte, se la storia
// può continuare, i tag, index delle opzioni, ecc.)
//
// la Canvas del dialogo (dialoguePanel) deve essere settata in OVERLAY, mentre quella del trigger in WORLD SPACE
// la Canvas deve avere la componente VERTICAL LAYOUT GROUP per gestire meglio i dialoghi in verticale
//
// se volessi usare delle condizioni devo farlo nel file di INK (da qui richiamo solo il file JSON)
