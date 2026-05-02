using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ClickableItem : MonoBehaviour 
{
    [Tooltip("Bu objenin kimligi")]
    public ItemId itemID = ItemId.None;

    private void OnMouseDown() 
    {
        GameManager.Instance.ProcessClick(itemID);
    }
}