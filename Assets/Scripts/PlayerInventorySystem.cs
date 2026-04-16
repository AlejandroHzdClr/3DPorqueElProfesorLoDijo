using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventorySystem : MonoBehaviour
{
    [SerializeField] private InputReaderSO inputReader;
    [SerializeField] private List<GameObject> items;


    private GameObject currentItem;
    private int currentIndex;
    private void Awake()
    {
        currentItem = items[currentIndex];
        currentItem.SetActive(true);
    }

    private void OnEnable()
    {
        inputReader.OnNewItem += NewIntemEquipped;
        inputReader.MouseOnNewItem += InputReaderOnMouseOnNewItem;
    }
    
    private void OnDisable()
    {
        inputReader.OnNewItem -= NewIntemEquipped;
        inputReader.MouseOnNewItem -= InputReaderOnMouseOnNewItem;
    }

    private void InputReaderOnMouseOnNewItem(float obj)
    {
        if (obj > 0)
        {
            currentIndex = (currentIndex + 1) % items.Count;
        }
        else
        {
            currentIndex = (currentIndex - 1 + items.Count) % items.Count;
        }
        
        NewIntemEquipped(currentIndex);
    }

    

    private void NewIntemEquipped(int index)
    {
        if (items[index] == null) return;

        currentItem.SetActive(false);
        currentItem = items[index];
        currentItem.SetActive(true);
    }
}
