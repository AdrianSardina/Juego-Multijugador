using System.Collections;
using UnityEngine;

public class Berserker : Modifier
{
    float duration;
    public Berserker(PlayerScript p)
    {
        this.player = p;
        id= 1;
        duration = 5f;
        timer =duration;
        modName = "berserker";
        description = "por 5 segundos puede recibir daño sin consecuencias";
        cooldown = 15;
        isUsable = true;
    }
    
    public override void Use()
    {
        Debug.Log("Berserker usado");
        player.canBeDamaged = false;
        player.StartCoroutine(SetCooldown());
        player.StartCoroutine(CheckDuration());
        player.ActiveMods.Add(this);
    }
    IEnumerator CheckDuration()
    {
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        RevertChanges();
    }
    void RevertChanges()
    {
        player.canBeDamaged = true;
        player.ActiveMods.Remove(this);
        Debug.Log("Berserker termino");
    }
}
