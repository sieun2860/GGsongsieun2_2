
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;

    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public UnityEvent onEnd;
    public UnityEvent onTalkStart;

    public GameObject prompt;
    public DialogueBox dialogueBox;
    public Sprite standingSprite;

    public void Say()
    {
        onTalkStart.Invoke();
        dialogueBox.Open(this);
    }

    public void ChangeTo(Talk next)
    {
        lines = next.lines;
        choice1 = next.choice1;
        choice2 = next.choice2;

        onChoice1 = next.onChoice1;
        onChoice2 = next.onChoice2;
        onEnd = next.onEnd;

        standingSprite = next.standingSprite;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(true);
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            dialogueBox.nearTalk = null;
        }
    }
}
