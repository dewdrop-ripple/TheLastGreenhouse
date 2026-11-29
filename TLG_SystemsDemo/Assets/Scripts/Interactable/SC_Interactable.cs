using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    protected void Update()
    {
        if (IsInteractable()) { tag = "Interactable"; }
        else { tag = "Untagged"; }
    }

    public abstract void Interact(Player player);

    public abstract bool IsInteractable();
}
