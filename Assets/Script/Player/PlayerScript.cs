using System.Collections;
using System.Collections.Generic;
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
    
    #region Components
    [HideInInspector] public Look lookScript;
    [HideInInspector] public Camera camera;
    [HideInInspector] public GameObject prefab;
    Rigidbody rb;
    MovementType movementType;
    Modifier currentMod;
    InputAction useMod;
    #endregion

    #region Stats  
    public State currentState;
    public float baseSpeed;
    public float currentSpeed;
    public float maxSpeed;
    public float lowestSpeed;
    int maxHp;
    int currentHp;
    public string team;
    public bool canControlPlayer;
    public bool isStuned;
    public bool canAttack;
    public bool canBeDamaged;
    public float stunedTime;
    public List<Modifier> ActiveMods;
    
    #endregion 
    private void Start()
    {
        stunedTime = 0f;
        baseSpeed = 10f;
        lowestSpeed = 3f;
        maxSpeed = 15f;
        currentSpeed = baseSpeed;
        useMod = InputSystem.actions.FindAction("UseMod");
        currentState = State.idle;
        lookScript = GetComponent<Look>();
        rb = GetComponent<Rigidbody>();

        // Aca se deberia asignar los componentes segun la partida;
        maxHp = 10;
        currentHp = maxHp;
        //team = "escapista";
        movementType = new Walk(camera.transform,rb);
        currentMod = new HombreTopo(this);
        canAttack = true;
        isStuned = false;
        canAttack = true;
        canBeDamaged = true;
        stunedTime = 0f;
        ActiveMods = new List<Modifier>();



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
        if (useMod.triggered && currentMod != null && currentState != State.stunned)               
               {
                currentMod.Activate();
               }
    }
    public void StunPlayer(float time) 
    {
        if (currentState == State.stunned) 
        { 
            if(stunedTime < time)
            {
                stunedTime = time;
            }
            
        }else 
        {
            currentState = State.stunned;
            isStuned = true;
            stunedTime = time;
            StartCoroutine(StunCountdown());
        }       
             
    }
    IEnumerator StunCountdown() 
    {
        while (stunedTime > 0) 
        {
            stunedTime -= Time.deltaTime;
            yield return null;
        }
        isStuned = false;
        currentState = State.idle;
    }
    public void ChangeSpeed(float amount, SpeedModifier mod) 
    {

        float newSpeed =Mathf.Clamp(currentSpeed + amount, lowestSpeed, maxSpeed);
        float speedDiff = newSpeed - currentSpeed; //calcula cuanto cambiara la velocidad 
        currentSpeed = newSpeed;
        mod.speedChanged = speedDiff; 
    }
}
