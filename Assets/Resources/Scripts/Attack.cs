using UnityEngine;
using System.Collections;

public class Attack : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _cooldownSeconds = 0.4f;
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] private WeaponHitbox _weaponHitbox;
    private bool _inCooldown = false;

    public void Strike()
    {
        if (_inCooldown) return;
        _playerAnimator.SetTrigger("slash");
        StartCoroutine(Cooldown(_cooldownSeconds));
    }

    IEnumerator Cooldown(float time)
    {
        _inCooldown = true;
        yield return new WaitForSeconds(time);
        _inCooldown = false;
    }

    // Called by Animation Event
    public void ApplyHitboxDamage()
    {
        _weaponHitbox.CheckOverlap(_damage);
    }
}