using UnityEngine;
using UnityEngine.InputSystem;

public class Movement3D : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        Vector3 input = Vector3.zero;
        if (kb.wKey.isPressed) input.z += 1;
        if (kb.sKey.isPressed) input.z -= 1;
        if (kb.aKey.isPressed) input.x -= 1;
        if (kb.dKey.isPressed) input.x += 1;

        input = input.normalized; // keeps diagonals from being faster
        transform.Translate(input * speed * Time.deltaTime, Space.World);
    }
}
