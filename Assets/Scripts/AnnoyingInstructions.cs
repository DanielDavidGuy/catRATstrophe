using UnityEngine;
using UnityEngine.InputSystem;

public class AnnoyingInstructions : MonoBehaviour
{
    protected PlayerInput input;
    protected InputAction continueAction;
    void Awake()
    {
        input = new PlayerInput();
        continueAction = input.Player.Place;
        GetComponent<CanvasGroup>().alpha = 1f;
    }

    void OnEnable()
    {
        input.Player.Enable();
    }

    void OnDisable()
    {
        input.Player.Disable();
    }

    void Update()
    {
        if (continueAction.WasPressedThisFrame())
        {
            Time.timeScale = 1f;
            LevelManager.gameOn = true;
            Destroy(gameObject);
        }
    }
}
