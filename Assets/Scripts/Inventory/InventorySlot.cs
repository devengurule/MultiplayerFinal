using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [field: SerializeField] public Slot slotId { get; private set; }
    [SerializeField] private Image iSprite;
    [SerializeField] private Image refillImage;
    [field: SerializeField] public GameObject highlight { get; private set; }
    [SerializeField] private TMP_Text iAmount;
    [SerializeField] private BombSO currentBomb;

    private void Start()
    {
        iSprite.enabled = false;
        refillImage.fillAmount = 0;
        highlight.SetActive(true);
        iAmount.text = "0";
    }

    public void SetRefill(float precent)
    {
        refillImage.fillAmount = precent;
    }

    public void SetAmount(int amount)
    {
        iAmount.text = amount.ToString();
    }

    private void SetItemSprite(Sprite itemSprite, bool isEnabled)
    {
        iSprite.sprite = itemSprite;
        iSprite.enabled = isEnabled;
    }

    public void SetBomb(BombSO newBomb)
    {
        SetItemSprite(newBomb.icon, true);

    }
}
