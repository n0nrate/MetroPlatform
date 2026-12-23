using UnityEngine;
using UnityEngine.Events;

namespace MetroPlatform
{
    public class Sensor : DebuggableMonoBehaviour
    {
        [SerializeField] private Collider2D _collider;
        [SerializeField] private UnityEvent _activated;

        private void OnTriggerEnter2D(Collider2D other)
        {
            ConditDebugLog("Sensor OnTriggerEnter2D");

            var damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                ConditDebugLog($"Sensor damageable: {damageable.GetType()}");
                _activated.Invoke();
            }
        }
    }
}
