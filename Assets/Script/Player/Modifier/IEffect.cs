using UnityEngine;

public interface IEffect
{
    int name { get; }
    int duration { get; }
    void ApplyEffect(PlayerScript target);

}
