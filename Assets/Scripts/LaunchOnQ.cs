using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class LaunchOnQ : MonoBehaviour
{
    [SerializeField] private float force = 15f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            rb.AddForce(Vector3.back * Mathf.Abs(force), ForceMode.Impulse);
        }
    }
}
