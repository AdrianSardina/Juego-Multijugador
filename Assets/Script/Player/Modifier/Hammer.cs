using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

//martillo de thormenta (lanzas un martizo que inflinge daño en area lineal y vuelve hacia ti infilgiendo un punto mas de daño)
public class Hammer : Modifier
{
    public GameObject projectilePrefab;
    
    public int damage;
    public float range;
    public float speed;

    public Hammer(PlayerScript p,GameObject prefab)
    {
        projectilePrefab = prefab;
        this.player = p;
        damage = 3;
        id = 1;
        range = 20f;
        timer = 0;
        modName = "martillo de thormenta";
        description = "Lanza un martillo que inflinge daño en area lineal y vuelve hacia ti infligiendo un punto mas de daño";
        cooldown = 5;
        isUsable = true;
        speed = 15f;
    }

    public override void Use()
    {
        if (isUsable)
        {
            
            GameObject projectile = GameObject.Instantiate(projectilePrefab, player.transform.position + player.transform.forward, Quaternion.identity);
            HammerProyectile hammerProyectile = projectile.GetComponent<HammerProyectile>();
            //mando los valores al proyectil.
            hammerProyectile.player = player;
            hammerProyectile.hammer = this;
            hammerProyectile.target = player.transform.position + player.lookScript.orientation.transform.forward * range;
            Debug.Log("Use martillo de thormenta");
            player.StartCoroutine(SetCooldown());
        }
        else 
        {
            Debug.Log("Habilidad en cooldown");
        }
       
    }
    
    

    
    
}
