using UnityEngine;

public class HombreTopo : SpeedModifier
{
    
    
    public HombreTopo(PlayerScript p)
    {
         
        this.player = p;       
        id = 3;
        timer = 0;
        modName = "Hombre Topo";
        description = "Lanza un martillo que inflinge daño en area lineal y vuelve hacia ti infligiendo un punto mas de daño";
        cooldown = 5;
        isUsable = true;
        speedAmount = 3f;
        duration = 5f;
        timer = duration;
    }

    public override void Use()
    {
        Debug.Log("Usando Hombre Topo");
        player.StartCoroutine(SetCooldown());
        player.ActiveMods.Add(this);
        player.ChangeSpeed(speedAmount, this);
        player.StartCoroutine(CheckDuration());
        player.canBeDamaged = false;

    }
    override public void RevertChanges()
    {
        base.RevertChanges();
        player.canBeDamaged = true;
        player.ActiveMods.Remove(this);
        Debug.Log("Hombre Topo terminado");
    }
}
