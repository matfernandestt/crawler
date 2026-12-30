using UnityEngine;

[CreateAssetMenu(fileName = "CursedPotItem", menuName = "Data/Cursed Pot Items/Cursed Pot Item")]
public class CursedPotItem : ScriptableObject
{
    public bool HasText;
    public string Text;
    public bool HasItem;
    public ItemData Item;
}
