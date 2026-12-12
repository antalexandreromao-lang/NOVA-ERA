using UnityEngine;

// Controles touch originais para Android: joystick à esquerda e combate à direita.
public class BRMobileControls : MonoBehaviour
{
    public float moveSpeed = 5.5f;
    public float lookSensitivity = 0.12f;
    private CharacterController controller;
    private BRWeaponController weapons;
    private Animator animator;
    private int moveFinger = -1;
    private Vector2 moveStart;
    private Vector2 moveValue;
    private int lookFinger = -1;
    private Vector2 lastLook;
    private bool combatEnabled;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        weapons = GetComponent<BRWeaponController>();
        animator = GetComponentInChildren<Animator>();
    }

    public void SetCombatEnabled(bool value)
    {
        combatEnabled = value;
        enabled = value;
    }

    private void Update()
    {
        if (!combatEnabled) return;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
            {
                if (touch.position.x < Screen.width * 0.48f && moveFinger == -1)
                {
                    moveFinger = touch.fingerId;
                    moveStart = touch.position;
                }
                else if (touch.position.x >= Screen.width * 0.48f && lookFinger == -1)
                {
                    lookFinger = touch.fingerId;
                    lastLook = touch.position;
                }
            }
            if (touch.fingerId == moveFinger)
            {
                if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                    moveValue = Vector2.ClampMagnitude((touch.position - moveStart) / 110f, 1f);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    moveFinger = -1;
                    moveValue = Vector2.zero;
                }
            }
            if (touch.fingerId == lookFinger)
            {
                if (touch.phase == TouchPhase.Moved)
                {
                    Vector2 delta = touch.position - lastLook;
                    transform.Rotate(Vector3.up, delta.x * lookSensitivity, Space.World);
                    lastLook = touch.position;
                }
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) lookFinger = -1;
            }
        }
        if (controller != null)
        {
            Vector3 movement = (transform.forward * moveValue.y + transform.right * moveValue.x) * moveSpeed;
            controller.SimpleMove(movement);
        }
        if (animator != null) animator.SetFloat("Speed", moveValue.magnitude);
    }

    private void OnGUI()
    {
        if (!combatEnabled) return;
        float size = Mathf.Clamp(Screen.width * 0.13f, 78f, 140f);
        Rect fire = new Rect(Screen.width - size * 1.45f, Screen.height - size * 1.75f, size, size);
        Rect reload = new Rect(Screen.width - size * 1.2f, Screen.height - size * 0.88f, size * 0.9f, size * 0.42f);
        Rect one = new Rect(Screen.width - size * 3.1f, Screen.height - size * 0.88f, size * 0.55f, size * 0.42f);
        Rect two = new Rect(Screen.width - size * 2.5f, Screen.height - size * 0.88f, size * 0.55f, size * 0.42f);
        Rect three = new Rect(Screen.width - size * 1.9f, Screen.height - size * 0.88f, size * 0.55f, size * 0.42f);
        Rect heal = new Rect(Screen.width - size * 2.8f, Screen.height - size * 2.0f, size * 0.72f, size * 0.48f);
        if (GUI.Button(fire, "ATIRAR") && weapons != null) weapons.FirePressed();
        if (GUI.Button(reload, "REC") && weapons != null) weapons.Reload();
        if (GUI.Button(one, "1") && weapons != null) weapons.Select(0);
        if (GUI.Button(two, "2") && weapons != null) weapons.Select(1);
        if (GUI.Button(three, "3") && weapons != null) weapons.Select(2);
        if (GUI.Button(heal, "CURA")) SendMessage("MobileHeal", SendMessageOptions.DontRequireReceiver);
        GUI.Label(new Rect(18, Screen.height - 120, 210, 35), "JOYSTICK: MOVER");
        GUI.Label(new Rect(Screen.width * 0.52f, Screen.height - 120, 240, 35), "ARRASTE: MIRAR");
    }
}
