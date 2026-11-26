
using UnityEngine;

[System.Serializable]
public class StandingImageData
{
    public Sprite sprite;
    public Vector2 position;
    public Vector2 size = new Vector2(800, 1000);
}

[System.Serializable]
public class StandingProfile
{
    public string speakerName;
    public StandingImageData[] standingSprites;
}
