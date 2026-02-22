using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class CraftRecipe : MonoBehaviour
{
    [SerializeField] private InventoryItem a;
    [SerializeField] private InventoryItem b;

    [SerializeField] private TMP_Text textA;
    [SerializeField] private TMP_Text textB;
    [SerializeField] private ResourceSO result;
    [SerializeField] private GameObject cantCraftSign;
    [SerializeField] private Button button;

    private bool hasResources = false;
    public void Craft()
    {
        if (!hasResources)
            return;

        PlayerMovement.Instance.UseResources(a);
        PlayerMovement.Instance.UseResources(b);
        PlayerMovement.Instance.AddResource(result);
    }

    private void Start()
    {
        //PlayerMovement.OnInventoryChange += UpdateRecipe;
        //UpdateRecipe();
        if (textA != null)
            textA.text = a.amount.ToString();
        if (textA != null)
            textB.text = b.amount.ToString();
    }
    private void OnDisable()
    {
        //PlayerMovement.OnInventoryChange -= UpdateRecipe;
    }
    public void Update()
    {
        bool hasA = a.amount == 0;
        bool hasB = b.amount == 0;
        foreach (InventoryItem item in PlayerMovement.Instance.GetInventory())
        {
            if (!hasA && item.resource == a.resource && item.amount >= a.amount)
                hasA = true;
            if (!hasB && item.resource == b.resource && item.amount >= b.amount)
                hasB = true;
        }

        hasResources = hasA && hasB;

        cantCraftSign.SetActive(hasResources);
        button.interactable = hasResources;
    }
}
