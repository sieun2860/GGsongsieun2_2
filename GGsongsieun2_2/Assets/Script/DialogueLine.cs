
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    [TextArea]
    public string text;

    [Min(0)]
    public int standingSpriteIndex;

    public Sprite portrait;
    [Header("Sound Settings")]
    public AudioClip soundEffect;
    public AudioSource soundSource;
    public AudioSource stopSoundSource;
}
