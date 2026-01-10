using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

//martillo de thormenta (lanzas un martizo que inflinge daño en area lineal y vuelve hacia ti infilgiendo un punto mas de daño)
public class Hammer : Modifier
{
    public GameObject projectilePrefab;
    
    public int damage;
    float range;
    public float speed;


    public override void Use()
    {
        if (isUsable)
        {
            GameObject hammer = Instantiate(projectilePrefab, player.transform.position, Quaternion.identity);
            Debug.Log("Use martillo de thormenta");
            StartCoroutine(SetCooldown());
        }
        else 
        {
            Debug.Log("Habilidad en cooldown");
        }
       
    }
    
    void Start()
    {
        player = GetComponent<PlayerScript>();
        damage = 3;
        id = 1;
        timer = 0;
        modName = "martillo de thormenta";
        description = "Lanza un martillo que inflinge daño en area lineal y vuelve hacia ti infligiendo un punto mas de daño";
        cooldown = 15;
        isUsable = true;
    }

    
    
}
