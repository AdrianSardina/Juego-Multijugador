using System.Collections;
using UnityEngine;


//Clase base para los modificadores que pueden tener los jugadores
public abstract class Modifier : MonoBehaviour
{
    public PlayerScript player;
    public string modName;
    public string description;
    public string iconPath;
    public bool isUsable;
    public int id;
    public int cooldown;
    public float timer;

   public IEnumerator SetCooldown()
    {
        timer = cooldown;
        isUsable = false;
        while (timer > 0)
        {
            yield return new WaitForSeconds(1);
            timer--;
        }
        isUsable = true;
    }
    public abstract void Use();
    public void Activate()
    {
        if (isUsable)
        {
            Use();
            StartCoroutine(SetCooldown());
        }
        else
        {
            Debug.Log("Modifier " + modName + " is on cooldown. Time left: " + timer + " seconds.");
        }
    }
}
