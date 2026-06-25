using UnityEngine;

public class SlotGameManager : MonoBehaviour
{
    [Header("Reels")]
    [SerializeField] private ReelController[] reels;

    [Header("Available Symbols")]
    [SerializeField] private SymbolType[] availableSymbols;

    [Header("References")]
    [SerializeField] private LeverController leverController;
    [SerializeField] private CoinManager coinManager;

    [Header("Spin Timing")]
    [SerializeField] private float firstReelSpinTime = 2f;
    [SerializeField] private float reelStopDelay = 0.5f;

    [Header("Payouts")]
    [SerializeField] private int normalWinMultiplier = 10;
    [SerializeField] private int sevenWinMultiplier = 100;

    private SymbolType[] results;
    private int completedReels;
    private bool spinInProgress;

    public void StartGameSpin()
    {
        if (spinInProgress || !IsConfigurationValid())
            return;

        if (!coinManager.TrySpendSpinCost())
        {
            Debug.Log("Not enough coins.");
            leverController.SetInteractable(false);
            return;
        }

        spinInProgress = true;
        completedReels = 0;
        results = new SymbolType[reels.Length];

        leverController.ShowLeverDown();

        for (int i = 0; i < reels.Length; i++)
        {
            int reelIndex = i;
            SymbolType targetResult = GenerateRandomSymbol();
            float spinDuration = firstReelSpinTime + reelIndex * reelStopDelay;

            results[reelIndex] = targetResult;
            reels[reelIndex].StartSpin(targetResult, spinDuration, result => HandleReelStopped(reelIndex, result));
        }
    }

    private SymbolType GenerateRandomSymbol()
    {
        int randomIndex = Random.Range(0, availableSymbols.Length);
        return availableSymbols[randomIndex];
    }

    private void HandleReelStopped(int reelIndex, SymbolType result)
    {
        results[reelIndex] = result;
        completedReels++;

        if (completedReels < reels.Length)
            return;

        EvaluateResults();

        spinInProgress = false;
        leverController.ShowLeverUp();
        leverController.SetInteractable(coinManager.CanAffordSpin);
    }

    private void EvaluateResults()
    {
        if (!AllSymbolsMatch())
        {
            Debug.Log($"YOU LOSE: {string.Join(", ", results)}");
            return;
        }

        int multiplier = results[0] == SymbolType.Seven ? sevenWinMultiplier : normalWinMultiplier;

        // Returns the original 10G bet plus the winnings.
        int payout = coinManager.SpinCost + coinManager.SpinCost * multiplier;

        coinManager.AddCoins(payout);

        if (results[0] == SymbolType.Seven)
        {
            Debug.Log($"JACKPOT! 7-7-7. You received {payout}G.");
            return;
        }

        Debug.Log($"YOU WIN! {results[0]} matched. You received {payout}G.");
    }

    private bool AllSymbolsMatch()
    {
        SymbolType firstResult = results[0];

        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != firstResult)
                return false;
        }

        return true;
    }

    private bool IsConfigurationValid()
    {
        if (reels == null || reels.Length == 0)
        {
            Debug.LogError("No reels assigned.");
            return false;
        }

        if (availableSymbols == null || availableSymbols.Length == 0)
        {
            Debug.LogError("No available symbols assigned.");
            return false;
        }

        if (leverController == null)
        {
            Debug.LogError("LeverController is not assigned.");
            return false;
        }

        if (coinManager == null)
        {
            Debug.LogError("CoinManager is not assigned.");
            return false;
        }

        foreach (ReelController reel in reels)
        {
            if (reel == null)
            {
                Debug.LogError("A reel reference is missing.");
                return false;
            }
        }

        return true;
    }

    private void OnValidate()
    {
        firstReelSpinTime = Mathf.Max(0.1f, firstReelSpinTime);
        reelStopDelay = Mathf.Max(0f, reelStopDelay);
        normalWinMultiplier = Mathf.Max(1, normalWinMultiplier);
        sevenWinMultiplier = Mathf.Max(normalWinMultiplier, sevenWinMultiplier);
    }
}