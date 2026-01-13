using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Look))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerScript : MonoBehaviour
{
    public enum State
    {
        idle,
        stunned,
        moving,
    }
    public State currentState;
    public Camera camera;
    public float baseSpeed;
    public float currentSpeed;
    Rigidbody rb;
    MovementType movementType;
    Look lookScript;
    Modifier currentMod;
    InputAction useMod;
    int maxHp;
    int currentHp;
    public string team;
   
    private void Start()
    {
        baseSpeed = 7f;
        currentSpeed = baseSpeed;
        useMod = InputSystem.actions.FindAction("UseMod");
        currentState = State.idle;
        lookScript = GetComponent<Look>();
        rb = GetComponent<Rigidbody>();

        // Aca se deberia asignar los componentes segun la partida;
        maxHp = 10;
        currentHp = maxHp;
        team = "escapista";
        movementType = new Walk(camera.transform,rb);
        currentMod = new Berserker(this); 


    }
    public void TakeDamage(int damage) 
    {
        this.currentHp -= damage;
        if (currentHp <= 0) 
        {
            Debug.Log("Player muerto");
            
        } 
    }
    private void Update()
    {
        
        if (currentState == State.stunned)
        {
            return;
        }
        else 
        {
            lookScript.Looking();
            movementType.Move(currentSpeed);
            if (movementType.IsMoving())
            { 
             currentState = State.moving;
            }
            else 
            {               
             currentState = State.idle;
            }
        }
        if (useMod.triggered && currentMod != null)               
               {
                currentMod.Activate();
               }
    }
}
