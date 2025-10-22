using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;
    public Sprite artwork;
    public int power;
    public int defense;
    public AudioClip sfx;
}
