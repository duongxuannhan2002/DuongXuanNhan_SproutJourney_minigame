using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 0.1f;
    public float checkDistance = 0.6f;
    public float groundCheckDistance = 2f;
    public Animator animator;

    private Vector3 moveDir = Vector3.zero;

    void Update()
    {
        if (moveDir != Vector3.zero)
        {
            Vector3 checkPos = transform.position + moveDir * checkDistance;

            Ray ray = new Ray(checkPos + Vector3.up * 0.5f, Vector3.down);
            Debug.DrawRay(ray.origin, ray.direction * groundCheckDistance, Color.red);

            if (Physics.Raycast(ray, out RaycastHit hit, groundCheckDistance))
            {
                transform.position += moveDir * moveSpeed * Time.deltaTime;
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
            }
            animator.SetInteger("isWalk", 1);
        }
        else
        {
            animator.SetInteger("isWalk", 0);
        }
    }
    public void MoveUp() => moveDir = Vector3.forward;
    public void MoveDown() => moveDir = Vector3.back;
    public void MoveLeft() => moveDir = Vector3.left;
    public void MoveRight() => moveDir = Vector3.right;

    public void StopMove() => moveDir = Vector3.zero;
}
