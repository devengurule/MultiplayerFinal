using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Slot slotId;
    [SerializeField] private Image iSprite;
    [SerializeField] private Image refillImage;
    [SerializeField] private GameObject highlight;
    [SerializeField] private TMP_Text iAmount;

    private void Start()
    {
        iSprite.enabled = false;
        refillImage.fillAmount = 0;
        highlight.SetActive(true);
        iAmount.text = "0";
    }

    public void ToggleHighlight(bool toggle)
    {
        highlight.SetActive(toggle);
    }

    public void SetRefill(float precent)
    {
        refillImage.fillAmount = precent;
    }

    public void SetAmount(int amount)
    {
        iAmount.text = amount.ToString();
    }

    public void SetItemSprite(Sprite itemSprite, bool isEnabled)
    {
        iSprite.sprite = itemSprite;
        iSprite.enabled = isEnabled;
    }
}
