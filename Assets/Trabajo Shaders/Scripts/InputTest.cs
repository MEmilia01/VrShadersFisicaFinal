using UnityEngine;

public class InputTest : MonoBehaviour
{
    [SerializeField] private ControllerInputReader input;

    private void Start() =>
        input.PrimaryButtonPressed += hand =>
        {
            Debug.Log($"Botón primario: {hand}");
            HapticFeedback.Send(hand, 0.5f, 0.15f);
        };
}