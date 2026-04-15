using UnityEngine;

namespace SciFiRogueLite.Combat
{
    public interface IDamageable
    {
        void TakeDamage(float damage, GameObject source = null);
    }
}
