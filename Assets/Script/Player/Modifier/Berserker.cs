using UnityEngine;

public class Berserker : Modifier
{
    
    void Start()
    {
        player = GetComponent<PlayerScript>();
        id = 1;
        timer = 0;
        modName = "berserker";
        description = "por 5 segundos puede recibir daño sin consecuencias";
        cooldown = 15;
        isUsable = true;
    }
    public override void Use()
    {
       Debug.Log("Berserker used");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
