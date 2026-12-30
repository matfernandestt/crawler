using UnityEngine;

public class CursedPotInteractable : MonoBehaviour
{
    [SerializeField] private CursedPotItem item;
    
    public void Interact()
    {
        if (item == null) return;
        CursedPotInteractionUi.Instance.OnInteract(item);
    }
}
