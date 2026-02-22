using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InventorySlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private Image icon;
    [SerializeField] private Image buttonBackground;
    private int slotIndex = 0;
    public void SetIndex(int index)
    {
        slotIndex = index;
        icon.color = new Color(1, 1, 1, 0);

    }
    private void Start()
    {
        PlayerMovement.OnInventoryChange += UpdateSlot;
        PlayerMovement.OnInventoryScroll += FocusSlot;
    }
    private void OnDisable()
    {
        PlayerMovement.OnInventoryChange -= UpdateSlot;
        PlayerMovement.OnInventoryScroll -= FocusSlot;
    }
    public void FocusSlot()
    {
        if (PlayerMovement.Instance.selectedSlot == slotIndex)
        {
            buttonBackground.color = new Color(1, 1, 1, 1f);
        }
        else
        {
            buttonBackground.color = new Color(1, 1, 1, .2f);
        }
    }

    public void UpdateSlot()
    {

        if (PlayerMovement.Instance.GetInventoryIndex(slotIndex) == null)
        {
            icon.sprite = null;
            amountText.text = "0";
            icon.color = new Color(1, 1, 1, 0);
            return;
        }
        icon.color = new Color(1, 1, 1, 1);
        amountText.text = PlayerMovement.Instance.GetInventoryIndex(slotIndex).amount.ToString();
        icon.sprite = PlayerMovement.Instance.GetInventoryIndex(slotIndex).resource.icon;
    }
}
