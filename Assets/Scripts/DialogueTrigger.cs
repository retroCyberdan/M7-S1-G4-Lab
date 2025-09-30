using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public GameObject canvasToShow;
    public TextAsset dialogueFile;

    private bool _isInRange;
    private bool _isDialogueStarted;

    private void Awake()
    {
        if (canvasToShow != null) canvasToShow.SetActive(false);
    }
    
    // Update is called once per frame
    private void Update()
    {
        if (_isInRange && Input.GetKeyDown(KeyCode.E) && !_isDialogueStarted)
        {
            _isDialogueStarted = true;
            //Debug.Log($"Dialogo iniziato");
            DialogueManager.Instance.StartDialogue(dialogueFile);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isInRange = true;
            canvasToShow.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isInRange = false;
            _isDialogueStarted = false;
            canvasToShow.SetActive(false);
            DialogueManager.Instance.dialoguePanel.SetActive(false);
        }
    }
}
