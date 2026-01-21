
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerProyectile : MonoBehaviour
{
    
    public PlayerScript player;
    public Vector3 target;   
    public Hammer hammer;
    GameObject model;
    HashSet<PlayerScript> playersDamaged;
    bool returning;

    private void Start()
    {
        model = transform.GetChild(0).gameObject;
        playersDamaged = new HashSet<PlayerScript>();
        returning = false;
        
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            PlayerScript targetPlayer = other.GetComponent<PlayerScript>();
            if (!playersDamaged.Contains(other.GetComponent<PlayerScript>()) && targetPlayer.team != player.team)
            {        
                Debug.Log("Hammer hit player " + targetPlayer.name);
                targetPlayer.TakeDamage(hammer.damage);
                playersDamaged.Add(targetPlayer);             
            }
        }
        else 
        {
            Debug.Log("HammerProyectile collided with non-player object: " + other.name);
        }
    }
    void Move() 
    {
        if (Vector3.Distance(transform.position,target)<0.2f ) 
        {
            if (returning) 
            {
                Destroy(gameObject);
            }
            returning = true;
            playersDamaged.Clear();
            target = player.transform.position;
        }
        if (returning)
        {
            target = player.transform.position;
        }
        transform.position = Vector3.MoveTowards(transform.position, target, hammer.speed * Time.deltaTime);
        //para que gire
        model.transform.Rotate(new Vector3(500 * Time.deltaTime,0, 0));
    }
    private void Update()
    {
        Move();
    }
}
