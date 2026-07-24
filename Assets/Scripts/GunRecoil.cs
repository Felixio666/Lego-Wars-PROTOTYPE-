using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

public class GunRecoil : MonoBehaviour
{
    [Header("Recoil Settings")]
    [SerializeField] float recoilAngle = 10f;//наскільки підіймається ствол(в градусах)
    [SerializeField] float sideRecoil = 1;// Наскільки відкидає вбоки ствол (в градусах)
    [SerializeField] float recoilTime = 0.5f;
   [SerializeField] AnimationCurve curve = new AnimationCurve();
    WeaponController weapon;


     IEnumerator Shoot()
    {
        if (weapon != null)
        {
            float time = 0;
            while(time<= recoilTime)
            {
                float t = time / recoilTime; // 0 → 1

                float currentRecoilY = recoilAngle * curve.Evaluate(t) /10;
                float currentRecoilX = sideRecoil * curve.Evaluate(t);
                time += Time.deltaTime;
                Debug.Log("Curernt recoil: " + currentRecoilY + "Time: " + time);
                Vector2 Recoil = new Vector2(currentRecoilY, Random.Range(-currentRecoilX, currentRecoilX));
                weapon.recoilamount = Recoil;
                yield return null;
            }
            
        }
    }
 
    public void EnableRecoil(WeaponController cntr)
    {
     weapon = cntr;
        
    }
    private void OnDisable()
    {
        weapon = null;
    }
    public void DoRecoil()
    {
        StartCoroutine(Shoot());
      

     
    }
}

