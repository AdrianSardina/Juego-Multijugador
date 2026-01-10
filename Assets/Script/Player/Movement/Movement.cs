using UnityEngine;

public abstract class MovementType
{
    public bool canMove;
    public int speed;
    abstract public void Move();
    abstract public bool IsMoving();
}
