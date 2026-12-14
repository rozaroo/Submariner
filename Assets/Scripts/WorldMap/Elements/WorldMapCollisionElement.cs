using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class WorldMapCollisionElement : WorldMapUIElement
{
    public event Action OnCollisionSubmarine; //NOTE: This is only if the GO requires other effects attached to it. Remove if unnecessary in the future.

    public bool IsPhotographed { get; private set; }

    public void MarkAsPhotographed()
    {
        if (IsPhotographed) return;

        IsPhotographed = true;
        GameEventChannel<OnWorldElementPhotographed>.RaiseEvent(new OnWorldElementPhotographed(this));
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.CompareTag("Exterior")) return; // check layer
        OnCollisionSubmarine?.Invoke();
        Destroy(gameObject);
    }
}   