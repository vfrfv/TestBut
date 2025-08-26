using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private Faction _factionOwner;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IDamageable damageable))
        {
            if (other.gameObject == gameObject)
                return;

            if (other.TryGetComponent(out FactionHolder targetFaction))
            {
                if (targetFaction.Faction == _factionOwner)
                    return; 
            }

            damageable.TakeDamage(_damage);

            if (gameObject.TryGetComponent(out Bullet bullet))
            {
                bullet.Gun.ReturnBullet(bullet);
            }
        }
    }
}

public enum Faction { Player, Enemy }