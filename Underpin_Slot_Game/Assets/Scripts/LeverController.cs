using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class LeverController : MonoBehaviour
{
    [Header("Lever Visuals")]
    [SerializeField] private GameObject leverUp;
    [SerializeField] private GameObject leverDown;

    [Header("Game Manager")]
    [SerializeField] private SlotGameManager gameManager;

    private BoxCollider2D leverCollider;
    private Camera mainCamera;
    private bool canBePulled = true;

    private void Awake()
    {
        leverCollider = GetComponent<BoxCollider2D>();
        mainCamera = Camera.main;

        if (!IsConfigurationValid())
        {
            enabled = false;
            return;
        }

        ShowLeverUp();
    }

    private void Update()
    {
        if (!canBePulled || Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        if (!leverCollider.OverlapPoint(worldPosition))
            return;

        gameManager.StartGameSpin();
    }

    public void ShowLeverDown()
    {
        canBePulled = false;
        leverUp.SetActive(false);
        leverDown.SetActive(true);
    }

    public void ShowLeverUp()
    {
        leverUp.SetActive(true);
        leverDown.SetActive(false);
    }

    public void SetInteractable(bool isInteractable)
    {
        canBePulled = isInteractable;
    }

    private bool IsConfigurationValid()
    {
        if (leverUp == null || leverDown == null)
        {
            Debug.LogError($"{name} has missing lever visuals.");
            return false;
        }

        if (gameManager == null)
        {
            Debug.LogError($"{name} has no SlotGameManager assigned.");
            return false;
        }

        if (mainCamera == null)
        {
            Debug.LogError("No camera is tagged MainCamera.");
            return false;
        }

        return true;
    }
}