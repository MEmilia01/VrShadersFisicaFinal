using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Reinicio")]
    [SerializeField] private bool allowRestart = true;
    [SerializeField] private float restartHoldSeconds = 1.5f;

    public bool IsTextRevealed { get; private set; }
    public bool IsDoorOpened { get; private set; }

    public event Action TextRevealed;
    public event Action DoorOpened;
    public event Action ObjectivesCompleted;

    private InputAction restartAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        string hold = $"hold(duration={restartHoldSeconds.ToString(CultureInfo.InvariantCulture)})";
        restartAction = new InputAction("Restart", InputActionType.Button,
                                        "<XRController>{LeftHand}/menuButton",
                                        interactions: hold);
        restartAction.AddBinding("<Keyboard>/r");
    }

    private void OnEnable()
    {
        if (!allowRestart || restartAction == null) return;
        restartAction.performed += OnRestartPerformed;
        restartAction.Enable();
    }

    private void OnDisable()
    {
        if (restartAction == null) return;
        restartAction.performed -= OnRestartPerformed;
        restartAction.Disable();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnRestartPerformed(InputAction.CallbackContext ctx) => RestartScene();

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NotifyTextRevealed()
    {
        if (IsTextRevealed) return;
        IsTextRevealed = true;
        TextRevealed?.Invoke();
        CheckObjectives();
    }

    public void NotifyDoorOpened()
    {
        if (IsDoorOpened) return;
        IsDoorOpened = true;
        DoorOpened?.Invoke();
        CheckObjectives();
    }

    private void CheckObjectives()
    {
        if (IsTextRevealed && IsDoorOpened)
        {
            Debug.Log("Objetivos completados");
            ObjectivesCompleted?.Invoke();
        }
    }
}