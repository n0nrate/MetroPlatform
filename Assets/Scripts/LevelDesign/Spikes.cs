using UnityEngine;

namespace MetroPlatform
{
    public class Spikes : DebuggableMonoBehaviour
    {
        [SerializeField] private float damage = 10f;

        void Start()
        {
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var damageable = other.GetComponent<IDamageable>();

            if (damageable != null)
            {
                if (Debugging)
                    Debug.Log("Spikes OnTriggerEnter2D");

                damageable.ReceiveDamage(damage);
            }
        }
    }
}
