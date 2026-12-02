using UnityEngine;
using TMPro; // Requires TextMeshPro

public class NPCDialogue : MonoBehaviour
{
    [Header("NPC Info")]
    [SerializeField] private string npcName = "Villager";
    [TextArea(2, 5)]

    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            nameText.text = npcName;
            bodyText.text = dialogueText;
            dialoguePanel.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialoguePanel.SetActive(false);
        }
    }
}