using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public GameObject namePanel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;
    public bool isOpen = false;
    public AudioSource dialogueSound;
    public Talk nearTalk;
    public Door nearDoor;
    public StandingProfile[] standingProfiles;
    public UnityEngine.UI.Image standingImage;

    private Talk current;
    private int index = 0;
    private bool choosing = false;
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame) { Choose(1); }
            else if (kb.digit2Key.wasPressedThisFrame) { Choose(2); }
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen) { Next(); }
            else if (nearTalk != null) { Open(nearTalk); }
            else if (nearDoor != null) { nearDoor.Use(); }
        }
    }
    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;
        panel.SetActive(true);
        if (standingImage != null)
        {
            standingImage.sprite = talk.standingSprite;
            standingImage.gameObject.SetActive(talk.standingSprite != null);
        }
        ShowLine();
    }
    void ShowLine()
    {
        DialogueLine line = current.lines[index];

        // 효과음 재생
        if (line.soundEffect != null && dialogueSound != null)
        {
            dialogueSound.PlayOneShot(line.soundEffect);
        }

        // 지정한 BGM 정지
        if (line.stopSoundSource != null)
        {
            line.stopSoundSource.Stop();
        }

        // 지정한 BGM 재생
        if (line.soundSource != null)
        {
            line.soundSource.Play();
        }

        // 화자 이름이 있는지 확인
        bool hasSpeaker = !string.IsNullOrWhiteSpace(line.speaker);

        // 이름이 있을 때만 이름칸 표시
        namePanel.SetActive(hasSpeaker);

        // 이름 설정
        nameText.text = hasSpeaker ? line.speaker : "";

        // 대사 설정
        bodyText.text = line.text;

        StandingProfile profile = null;

        if (standingProfiles != null)
        {
            foreach (StandingProfile p in standingProfiles)
            {
                if (p.speakerName == line.speaker)
                {
                    profile = p;
                    break;
                }
            }
        }


        if (profile != null &&
            profile.standingSprites != null &&
            line.standingSpriteIndex >= 0 &&
            line.standingSpriteIndex < profile.standingSprites.Length &&
            profile.standingSprites[line.standingSpriteIndex] != null &&
            profile.standingSprites[line.standingSpriteIndex].sprite != null)
        {
            StandingImageData data =
                profile.standingSprites[line.standingSpriteIndex];

            standingImage.sprite = data.sprite;
            standingImage.gameObject.SetActive(true);

            RectTransform rt =
                standingImage.GetComponent<RectTransform>();

            rt.anchoredPosition = data.position;
            rt.sizeDelta = data.size;
        }
        else
        {
            standingImage.gameObject.SetActive(false);
        }


        bool last = index == current.lines.Length - 1;

        if (last && current.choice1 != "")
        {
            ShowChoices();
        }
    }
    void Next()
    {
        index += 1;
        if (index < current.lines.Length) { ShowLine(); }
        else
        {
            Talk ended = current;
            Close();
            ended.onEnd.Invoke();
        }
    }

    void ShowChoices()
    {
        choosing = true;
        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;
        choicePanel.SetActive(true);
    }
    void Choose(int number)
    {
        Talk chosen = current;
        Close();
        if (number == 1) { chosen.onChoice1.Invoke(); }
        else { chosen.onChoice2.Invoke(); }
    }
    void Close()
    {
        choosing = false;
        isOpen = false;
        panel.SetActive(false);
        if (standingImage != null)
        {
            standingImage.gameObject.SetActive(false);
        }
        choicePanel.SetActive(false);
    }
}
