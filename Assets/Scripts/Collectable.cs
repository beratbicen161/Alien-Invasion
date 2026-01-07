using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] public bool isRefreshment;
    public void DestroyCollectable()
    {
        Destroy(gameObject);
    }
}