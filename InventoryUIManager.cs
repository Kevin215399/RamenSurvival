using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUIManager : MonoBehaviour
{
    [SerializeField] private Transform canvas;

    [SerializeField] private GameObject prefab;
    [SerializeField] private int primarySlots = 10;
    [SerializeField] private float spacing = 0;


    private void Start()
    {
        for (int i = 0; i < primarySlots; i++)
        {
            GameObject x = Instantiate(prefab, canvas);
            x.GetComponent<RectTransform>().anchoredPosition = new Vector2(-(primarySlots / 2 * spacing) + i * spacing + spacing / 2, 5);
            x.GetComponent<InventorySlot>().SetIndex(i);
        }
    }
}
