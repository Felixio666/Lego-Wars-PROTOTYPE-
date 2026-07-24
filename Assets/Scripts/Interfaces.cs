using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface Shootable
{
    void Shoot();
    IEnumerator Reload(float time);
    void Getweaponcontroller(WeaponController firer);
    void Damage(float damage,Damagable DamagedObject,WeaponController killer);
    void Scope(bool isScoping);

}
public interface Damagable
{
    void Takedamage(float damage, WeaponController killer);
    void Heal(float healing);
    void Death(WeaponController killer);

}

