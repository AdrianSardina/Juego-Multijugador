using UnityEngine;

public abstract class MovementType
{
    public bool canMove;
    
    abstract public void Move(float speed);
    abstract public bool IsMoving();
}
