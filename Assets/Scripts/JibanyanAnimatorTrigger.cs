using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class JibanyanAnimatorTrigger : MonoBehaviour
{
    [SerializeField] private string triggerName = "Play";

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            animator.ResetTrigger(triggerName);
            animator.SetTrigger(triggerName);
        }
    }
}
