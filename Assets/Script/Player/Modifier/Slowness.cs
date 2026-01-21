using UnityEngine;

public class Slowness : SpeedModifier
{
    public GameObject projectilePrefab;
    public float speed;
    
    
    public Slowness(PlayerScript p, GameObject prefab)
    {
        projectilePrefab = prefab;
        this.player = p;        
        id = 2;       
        timer = 0;
        modName = "Slowness";
        description = "te puedo hechar una pocion para hacerte mas lento por un tiempo, hay regular la velocidad para que no este roto";
        cooldown = 5;
        isUsable = true;
        speed = 10f;
        duration = 3f;
        speedAmount = -4f;

    }
    public override void Use()
    {
        if (isUsable)
        {
            GameObject projectile = GameObject.Instantiate(projectilePrefab, player.transform.position + player.transform.forward, Quaternion.identity);
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            rb.AddForce(player.lookScript.orientation.transform.forward * speed, ForceMode.Impulse);
            player.StartCoroutine(SetCooldown());
        }
        else
        {
            Debug.Log("Habilidad en cooldown");
        }
    }
}
