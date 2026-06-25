using UnityEngine;

public enum SymbolType
{
    Cherry,
    Seven,
    Bell,
    Bar
}

public class SlotSymbol : MonoBehaviour
{
    [SerializeField] private SymbolType symbolType;

    public SymbolType Type => symbolType;

    public void SetSymbolType(SymbolType newType)
    {
        symbolType = newType;
    }
}