
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Cutscene : MonoBehaviour
{
    public DialogueLine[] lines;
    public Image picture;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public string nextScene;

    private int index = 0;

    void Start()
    {
        Time.timeScale = 1f;

        if (lines == null || lines.Length == 0)
        {
            Debug.LogError("컷신 대사가 등록되지 않았습니다.");
            return;
        }

        Show();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            index += 1;

            if (index < lines.Length)
            {
                Show();
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void Show()
    {
        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;

        if (picture != null)
        {
            picture.sprite = lines[index].portrait;
            picture.gameObject.SetActive(lines[index].portrait != null);
        }
    }
}
