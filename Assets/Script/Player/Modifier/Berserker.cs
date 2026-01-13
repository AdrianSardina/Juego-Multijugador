using UnityEngine;

public class Berserker : Modifier
{
    
    public Berserker(PlayerScript p)
    {
        this.player = p;
        id= 1;
        timer=0;
        modName = "berserker";
        description = "por 5 segundos puede recibir daño sin consecuencias";
        cooldown = 15;
        isUsable = true;
    }
    //void Start()
    //{
    //    player = GetComponent<PlayerScript>();
    //    id = 1;
    //    timer = 0;
    //    modName = "berserker";
    //    description = "por 5 segundos puede recibir daño sin consecuencias";
    //    cooldown = 15;
    //    isUsable = true;
    //}
    public override void Use()
    {
       Debug.Log("Berserker used");
       player.StartCoroutine(SetCooldown());
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
