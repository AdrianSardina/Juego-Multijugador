using UnityEngine;

public abstract class Effect
{
    public string effectName;
    public int duration;
    public abstract void Apply(GameObject target);
}
