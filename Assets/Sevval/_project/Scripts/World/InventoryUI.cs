
using UnityEngine;
using TMPro;

namespace Sevval
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private TMP_Text inventoryText;
        [SerializeField] private TMP_Text keyText;

        void Update()
        {
            if (inventory == null)
                return;

            if (inventoryText != null)
            {
                inventoryText.text = "Stone: " + inventory.StoneCount;
            }

            if (keyText != null)
            {
                keyText.text = inventory.HasKey ? "1/1 Key" : "0/1 Key";
            }
        }
    }
}
