using UnityEngine;

namespace SciFiRogueLite.Simple.Combat
{
    public interface IDamageable
    {
        void TakeDamage(float damage, GameObject source = null);
    }
}
