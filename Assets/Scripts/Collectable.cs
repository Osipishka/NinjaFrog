using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private int count;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<CollectItems>(out CollectItems otherCollectItems))
        {
            otherCollectItems.Additem(count);
            Destroy(gameObject);
        }
    }
}
