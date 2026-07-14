using Unity.Entities;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public class GameInput : MonoBehaviour {

    public static GameInput Instance { get; private set; }

    private PlayerInputActions playerInputActions;

    private void Awake() {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
        Instance = this;
    }

    public Vector2 GetMovementVectorNormalised() {
        return playerInputActions.Player.Move.ReadValue<Vector2>().normalized;
    }

    private void OnDestroy() {
        playerInputActions.Disable();
    }
}
