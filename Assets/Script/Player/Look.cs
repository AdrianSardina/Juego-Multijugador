using UnityEngine;
using UnityEngine.InputSystem;
public class Look : MonoBehaviour
{
    InputAction look;
    public Transform orientation;    
    public float horizontal;
    public float vertical;
    float xRotation;
    float yRotation;
    float sensitivity;
    void Start()
    {
        look = InputSystem.actions.FindAction("Look");
        sensitivity = 10f;
    }

    public void Looking()
    {
        horizontal = look.ReadValue<Vector2>().x * Time.deltaTime * sensitivity;
        vertical = look.ReadValue<Vector2>().y * Time.deltaTime * sensitivity;

        yRotation += horizontal;
        xRotation -= vertical;
        xRotation = Mathf.Clamp(xRotation, -30f, 70f);


        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
        orientation.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
    
}
