using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CursedPotInteractionUi : MonoBehaviour
{
    [SerializeField] private Button btn;
    [SerializeField] private GameObject window;
    [SerializeField] private TextMeshProUGUI textField;
    [SerializeField] private Image imageField;

    private ItemData _currentItem;

    public static CursedPotInteractionUi Instance;

    private void Awake()
    {
        Instance = this;
        
        window.SetActive(false);
        btn.onClick.AddListener(OnConfirm);
    }

    private void OnConfirm()
    {
        if (_currentItem != null)
        {
            PlayerInventory.Instance.Inventory.Add(_currentItem);
            _currentItem = null;
        }
        PlayerReferences.Instance.movement.FreezeMovement(false);
        window.SetActive(false);
    }

    public void OnInteract(CursedPotItem item)
    {
        window.SetActive(true);
        
        textField.gameObject.SetActive(item.HasText);
        if(item.HasText)
        {
            textField.text = item.Text;
        }
        imageField.gameObject.SetActive(item.HasItem);
        if (item.HasItem)
        {
            imageField.sprite = item.Item.itemIcon;
            _currentItem = item.Item;
        }

        PlayerReferences.Instance.movement.FreezeMovement(true);
    }
}
