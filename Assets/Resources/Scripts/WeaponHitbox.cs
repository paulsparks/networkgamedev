using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    [SerializeField] private Collider _hitboxCollider;
    private LayerMask _layerMask;

    void Start()
    {
        _layerMask = LayerMask.GetMask("Hittable");
        _hitboxCollider.isTrigger = true;
    }

    public void CheckOverlap(int damage)
    {
        // Get all colliders overlapping this trigger on the Hittable layer
        Collider[] hits = Physics.OverlapBox(
            _hitboxCollider.bounds.center,
            _hitboxCollider.bounds.extents,
            transform.rotation,
            _layerMask
        );

        foreach (Collider hit in hits)
        {
            Hitbox hitbox = hit.GetComponent<Hitbox>();
            if (hitbox == null) continue;

            // If the hitbox is a player and is us then don't damage.
            if (hitbox.player != null && hitbox.player.photonView.IsMine)
            {
                continue;
            }

            hitbox.Damage(damage);
            break;
        }
    }
}