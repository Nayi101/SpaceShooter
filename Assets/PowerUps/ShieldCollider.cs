using UnityEngine;

public class ShieldCollider : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.gameObject.name == "EnemyShot(Clone)")
        {
            Destroy(other.gameObject);
        }
    }
}
