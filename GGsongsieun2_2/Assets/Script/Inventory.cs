
using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;

    void Start()
    {
        keys = GameData.keys;
        keyText.text = "열쇠 " + keys;
    }

    public void AddKey()
    {
        keys++;
        GameData.keys = keys;
        keyText.text = "열쇠 " + keys;
    }
    public bool UseKey()
    {
        if (keys <= 0)
        {
            return false;
        }

        keys--;
        GameData.keys = keys;
        keyText.text = "열쇠 " + keys;

        return true;
    }
}
