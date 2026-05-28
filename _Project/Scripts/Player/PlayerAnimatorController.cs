using UnityEngine;
using Unity.Netcode;

public class PlayerAnimatorController : NetworkBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CharacterController characterController;

    private void Update()
    {
        if (!IsOwner) return;

        // Velocidad horizontal del personaje
        Vector3 horizontalVelocity = new Vector3(
            characterController.velocity.x, 0, characterController.velocity.z);
        float speed = horizontalVelocity.magnitude;

        animator.SetFloat("Speed", speed);
        animator.SetBool("IsGrounded", characterController.isGrounded);
    }
}