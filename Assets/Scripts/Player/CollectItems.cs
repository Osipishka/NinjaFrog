using UnityEngine;

public class CollectItems : MonoBehaviour
{
    [SerializeField] private int itemCount;
    [SerializeField] internal UIManager manager;
    public void Additem(int count)
    {
        itemCount += count;
        manager.UpdateItemCount(itemCount);
        SoundManager.Instance.Play("Collect");
    }
}