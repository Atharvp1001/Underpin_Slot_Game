using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReelController : MonoBehaviour
{
    [Header("Symbols")]
    [SerializeField] private List<SlotSymbol> symbols;

    [Header("Reel Positions")]
    [SerializeField] private Transform resultPosition;
    [SerializeField] private float symbolSpacing = 2f;
    [SerializeField] private float bottomLimit = -5f;

    [Header("Spin Settings")]
    [SerializeField] private float spinSpeed = 12f;
    [SerializeField] private float slowdownDuration = 1.5f;

    private float reelHeight;
    private bool isSpinning;

    public bool IsSpinning => isSpinning;

    private void Awake()
    {
        if (!IsConfigurationValid())
        {
            enabled = false;
            return;
        }

        ArrangeSymbols();
        reelHeight = symbols.Count * symbolSpacing;
    }

    public void StartSpin(SymbolType targetType, float spinDuration, Action<SymbolType> onCompleted)
    {
        if (isSpinning)
            return;

        StartCoroutine(SpinRoutine(targetType, spinDuration, onCompleted));
    }

    private IEnumerator SpinRoutine(SymbolType targetType, float spinDuration, Action<SymbolType> onCompleted)
    {
        SlotSymbol targetSymbol = FindSymbol(targetType);

        if (targetSymbol == null)
        {
            Debug.LogError($"{name} does not contain the symbol {targetType}.");
            yield break;
        }

        isSpinning = true;

        float timer = 0f;

        while (timer < spinDuration)
        {
            timer += Time.deltaTime;
            MoveSymbols(spinSpeed * Time.deltaTime);
            yield return null;
        }

        float resultY = resultPosition.localPosition.y;
        float targetY = targetSymbol.transform.localPosition.y;
        float stoppingDistance = Mathf.Repeat(targetY - resultY, reelHeight);

        timer = 0f;
        float previousDistance = 0f;

        while (timer < slowdownDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / slowdownDuration);
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);
            float travelledDistance = stoppingDistance * easedProgress;
            float frameDistance = travelledDistance - previousDistance;

            MoveSymbols(frameDistance);
            previousDistance = travelledDistance;

            yield return null;
        }

        AlignSymbolToResult(targetSymbol);

        isSpinning = false;
        onCompleted?.Invoke(targetSymbol.Type);
    }

    private void ArrangeSymbols()
    {
        Vector3 firstPosition = symbols[0].transform.localPosition;

        for (int i = 0; i < symbols.Count; i++)
        {
            Vector3 position = firstPosition;
            position.y = firstPosition.y + i * symbolSpacing;

            symbols[i].transform.localPosition = position;
        }
    }

    private void MoveSymbols(float distance)
    {
        foreach (SlotSymbol symbol in symbols)
        {
            Vector3 position = symbol.transform.localPosition;
            position.y -= distance;

            while (position.y < bottomLimit)
                position.y += reelHeight;

            symbol.transform.localPosition = position;
        }
    }

    private void AlignSymbolToResult(SlotSymbol targetSymbol)
    {
        float correction = resultPosition.localPosition.y - targetSymbol.transform.localPosition.y;

        foreach (SlotSymbol symbol in symbols)
        {
            Vector3 position = symbol.transform.localPosition;
            position.y += correction;

            while (position.y < bottomLimit)
                position.y += reelHeight;

            while (position.y >= bottomLimit + reelHeight)
                position.y -= reelHeight;

            symbol.transform.localPosition = position;
        }
    }

    private SlotSymbol FindSymbol(SymbolType targetType)
    {
        foreach (SlotSymbol symbol in symbols)
        {
            if (symbol.Type == targetType)
                return symbol;
        }

        return null;
    }

    private bool IsConfigurationValid()
    {
        if (symbols == null || symbols.Count == 0)
        {
            Debug.LogError($"{name} has no symbols assigned.");
            return false;
        }

        if (resultPosition == null)
        {
            Debug.LogError($"{name} has no result position assigned.");
            return false;
        }

        foreach (SlotSymbol symbol in symbols)
        {
            if (symbol == null)
            {
                Debug.LogError($"{name} has a missing symbol reference.");
                return false;
            }
        }

        return true;
    }

    private void OnValidate()
    {
        spinSpeed = Mathf.Max(0f, spinSpeed);
        symbolSpacing = Mathf.Max(0.1f, symbolSpacing);
        slowdownDuration = Mathf.Max(0.1f, slowdownDuration);
    }
}