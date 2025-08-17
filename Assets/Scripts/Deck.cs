using UnityEngine;
using System;
using System.Collections.Generic;

public class Deck : MonoBehaviour
{

    public TextAsset cardFile;

    private List<Card> pile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Parse the JSON file of card data
        CardList list = JsonUtility.FromJson<CardList>(cardFile.text);

        // create the deck pile
        pile = new List<Card>();
        // add cards according to their quantity in the data file
        foreach (Card card in list.sane_cards)
        {
            for (int i = 0; i < card.quantity; i++)
            {
                pile.Add(card);
            }
        }

        foreach (Card card in list.insane_cards)
        {
            for (int i = 0; i < card.quantity; i++)
            {
                pile.Add(card);
            }
        }

        // shuffle the deck
        pile.Shuffle();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Draw()
    {
        Card card = pile.Pop();
        print(card.name);
    }
}
