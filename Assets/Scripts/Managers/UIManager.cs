using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set;}
    private CardData currentCard;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Image artworkImage;
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private TextMeshProUGUI defenseText;

    public void ShowRandomCard()
    {
        var card = CardManager.Instance.GetRandomCard();
        currentCard = card;
        titleText.text = card.cardName.ToString();
        artworkImage.sprite = card.artwork;
        powerText.text = card.power.ToString();
        defenseText.text = card.defense.ToString();
        AudioManager.Instance.PlaySFX(card.sfx);
    }

    public void PlayCurrentCardSFX()
    {
        if (currentCard != null)
        {
            AudioManager.Instance.PlaySFX(currentCard.sfx);
        }
    }

}
