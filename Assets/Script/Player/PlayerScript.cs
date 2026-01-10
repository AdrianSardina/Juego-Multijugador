using UnityEngine;
using UnityEngine.InputSystem;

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
        useMod = InputSystem.actions.FindAction("UseMod");
        currentState = State.idle;
        lookScript = GetComponent<Look>();
        rb = GetComponent<Rigidbody>();

        // Aca se deberia asignar los componentes segun la partida;
        maxHp = 10;
        currentHp = maxHp;
        team = "escapista";
        movementType = new Walk(camera.transform,rb,2);
        currentMod = gameObject.AddComponent<Hammer>();
       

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
            movementType.Move();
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
