using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    public static CardManager Instance {get; private set;}

    [SerializeField] private List<CardData> deck = new List<CardData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [ContextMenu("Draw Card")]
    public CardData GetRandomCard()
    {
        int index = Random.Range(0, deck.Count);
        Debug.Log(deck[index].name);


        return deck [index];
    }

}
