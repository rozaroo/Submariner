using JetBrains.Annotations;
using UnityEngine;

public class PlayerGameplayState : State
{
    protected PlayerGameplayState(StateMachine sm) : base(sm) { }

    // Mapa y cursor que corresponden a este estado. Lo usa PauseMenu al reanudar.
    public virtual string ExpectedActionMap => "Player";
    public virtual CursorLockMode ExpectedLockMode => CursorLockMode.Locked;
    public virtual bool ExpectedCursorVisible => false;
}