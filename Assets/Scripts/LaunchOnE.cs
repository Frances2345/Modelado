using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class LaunchOnE : MonoBehaviour
{
    [SerializeField] private float force = 15f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            rb.AddForce(Vector3.forward * Mathf.Abs(force), ForceMode.Impulse);
        }
    }
}
