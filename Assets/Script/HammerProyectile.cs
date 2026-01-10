
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerProyectile : MonoBehaviour
{
    
    public PlayerScript player;
    public Vector3 target;
    HashSet<PlayerScript> playersDamaged;
    Hammer hammer;
    bool returning;

    private void Start()
    {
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
                    targetPlayer.TakeDamage(hammer.damage);
                    playersDamaged.Add(targetPlayer);             
            }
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
        transform.position = Vector3.MoveTowards(transform.position, target, 10 * Time.deltaTime);

    }
    private void Update()
    {
        Move();
    }
}
