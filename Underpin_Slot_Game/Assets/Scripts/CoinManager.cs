using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private int startingCoins = 1000;
    [SerializeField] private int spinCost = 10;

    [Header("UI")]
    [SerializeField] private TMP_Text coinText;

    private int currentCoins;

    public int CurrentCoins => currentCoins;
    public int SpinCost => spinCost;
    public bool CanAffordSpin => currentCoins >= spinCost;

    private void Awake()
    {
        currentCoins = startingCoins;
        UpdateCoinText();
    }

    public bool TrySpendSpinCost()
    {
        if (!CanAffordSpin)
            return false;

        currentCoins -= spinCost;
        UpdateCoinText();

        return true;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        currentCoins += amount;
        UpdateCoinText();
    }

    private void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = $"{currentCoins}G";
    }

    private void OnValidate()
    {
        startingCoins = Mathf.Max(0, startingCoins);
        spinCost = Mathf.Max(1, spinCost);
    }
}