using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class Jibanyan2AnimatorTrigger : MonoBehaviour
{
    [SerializeField] private string triggerName = "Play";

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            animator.ResetTrigger(triggerName);
            animator.SetTrigger(triggerName);
        }
    }
}
