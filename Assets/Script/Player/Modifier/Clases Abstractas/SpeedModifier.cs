using System.Collections;
using UnityEngine;

public abstract class SpeedModifier : Modifier
{
    public float speedAmount; // cuanto cambia la velocidad
    public float duration; // por cuanto tiempo
    public float speedChanged; //guardo cuanto cambio en realidad para revertirlo despues
    public float timer;
    public IEnumerator CheckDuration() 
    {
        while (timer > 0) 
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        RevertChanges();
    }
   virtual public void RevertChanges() 
    {
        player.ChangeSpeed(-speedChanged, this);
        speedChanged = 0;
        timer = duration;
    }   
}
