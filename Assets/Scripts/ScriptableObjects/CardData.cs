using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    public Sprite artwork;
    public int power;
    public int defense;
}
