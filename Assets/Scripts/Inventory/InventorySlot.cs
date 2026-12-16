using System.Collections;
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
    [field: SerializeField] public BombSO currentBomb {  get; private set; }

    private bool inCooldown;
    private bool inRecharge;
    private int amount;

    private void Start()
    {
        if (currentBomb == null)
        {
            iSprite.enabled = false;
            refillImage.fillAmount = 0;

            amount = 0;
            iAmount.text = amount.ToString();
            iAmount.enabled = false;
        }
        else UpdateInitalInventoryStats();
    }

    private void UpdateInitalInventoryStats()
    {
        SetItemSprite(currentBomb.icon, true);
        refillImage.fillAmount = 0;
        SetAmount(currentBomb.baseAmount, true);
    }

    private void SetItemSprite(Sprite itemSprite, bool isEnabled)
    {
        iSprite.sprite = itemSprite;
        iSprite.enabled = isEnabled;
    }

    private void SetRefill(float precent)
    {
        refillImage.fillAmount = precent;
    }

    private void SetAmount(int amount, bool isEnabled)
    {
        this.amount = amount;
        iAmount.text = this.amount.ToString();
        iAmount.enabled = isEnabled;
    }

    public void AddBomb(BombSO newBomb)
    {
        currentBomb = newBomb;

        SetItemSprite(currentBomb.icon, true);
        refillImage.fillAmount = 0;
        SetAmount(currentBomb.baseAmount, true);
    }

    private void RemoveBomb()
    {
        currentBomb = null;

        iSprite.enabled = false;
        refillImage.fillAmount = 0;

        amount = 0;
        iAmount.text = amount.ToString();
        iAmount.enabled = false;
    }

    public bool CanUseBomb()
    {
        if (currentBomb == null) return false;
        if (amount <= 0) return false;
        if (inCooldown) return false;

        return true;
    }

    public void UseBomb()
    {
        amount--;
        SetAmount(amount, true);

        if (amount <= 0 && !currentBomb.isUnlimited)
        {
            RemoveBomb();
            return;
        }

        StartCoroutine(BombCooldown());

        if (currentBomb.isUnlimited && !inRecharge) StartCoroutine(BombRecharge());
    }

    private IEnumerator BombCooldown()
    {
        inCooldown = true;

        float counter = 0;

        while (counter < currentBomb.cooldown)
        {
            counter += Time.deltaTime;

            SetRefill(1 - (counter /  currentBomb.cooldown));

            yield return null;
        }

        inCooldown = false;
    }

    private IEnumerator BombRecharge()
    {
        inRecharge = true;

        float counter = 0;

        while (counter < currentBomb.recharge)
        {
            counter += Time.deltaTime;

            yield return null;
        }

        amount++;
        SetAmount(amount, true);

        inRecharge = false;

        // Start another recharge if the current amount doesnt equal the max
        if (amount != currentBomb.baseAmount) StartCoroutine(BombRecharge());
    }
}
