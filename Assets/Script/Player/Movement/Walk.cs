using UnityEngine;
using UnityEngine.InputSystem;
public class Walk : MovementType
{
    Vector3 direction;
    Transform cameraTransform;
    Rigidbody rb;
    Vector3 input= new Vector3(0,0,0);
    InputAction move;
    public Walk(Transform camTransform, Rigidbody rigidbody, int walkSpeed)
    {
        cameraTransform = camTransform;
        rb = rigidbody;
        speed = walkSpeed;
        canMove = true;
        move = InputSystem.actions.FindAction("Move");
    }
    public override void Move()
    {
        input.x = move.ReadValue<Vector2>().x;
        input.z = move.ReadValue<Vector2>().y;
        direction = SetDirection();
      

        direction.x = direction.x * speed;
        direction.z = direction.z * speed;
        direction.y = rb.linearVelocity.y;
        rb.linearVelocity = direction;
    }
    Vector3 SetDirection()
    {
        Vector3 inputDirection = new Vector3(input.x, 0, input.z).normalized;
        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();
            return forward * inputDirection.z + right * inputDirection.x;
        }
        else
        {
            return inputDirection;
        }
    }
    public override bool IsMoving()
    {
        return input.x != 0 || input.z != 0;
    }
}
