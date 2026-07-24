using System.Collections;
using System.Collections.Generic;
using UnityEngine;
enum Type
{
    He,
    Heat,
    PS
}

public class HighCalliberGun : MonoBehaviour,Shootable,Damagable
{
    [Header("Gun Characteristics")]
    [SerializeField] int rounds;
    [SerializeField] float explosiveMass;
    [SerializeField] float radius;
    [SerializeField] float reloadTime;
    [SerializeField] float fireRate;
    [SerializeField] float penetration;
    [SerializeField] float damage;
    [SerializeField] int roundsSize;

    [Header("Balistics")]
    [SerializeField] float shallSpeed;
    [SerializeField] float rotating;
    [SerializeField] float maxdistance;

    [Header("Others")]
    [SerializeField] Transform Barel;
    [SerializeField] Camera scope;
    [SerializeField] GameObject rocket;
    [SerializeField] Type type;
    [SerializeField] GameObject explosion;
    [SerializeField] float maxHealth;
    [SerializeField] bool hasRecoil = false;

    int currentRound;
    float Health = 0;
    WeaponController firer;
    bool isPickedUp = false;
    GunRecoil recoil;

    int roundsLeft = 0;
    bool isReloding = false;


    bool canShoot = true;
    void Start()
    {
        if(hasRecoil)
        recoil = GetComponent<GunRecoil>();

        Health = maxHealth;
        currentRound = rounds;
        roundsSize = roundsLeft;
    }

    void Update()
    {
        if (firer != null)
        {
           isPickedUp = true;
            return;
        }
            
        if (transform.root.CompareTag("Player"))
        {
            firer = transform.root.GetComponent<WeaponController>();
            isPickedUp = true;
        }
        else if (firer == null)
        {
            isPickedUp = false;
        }

    }

    public IEnumerator Reload(float time)
    {
        isReloding = true;
        canShoot = false;
        yield return new WaitForSeconds(time);
        currentRound = rounds;

        canShoot = true;
        isReloding = false;
    }

    public IEnumerator Wait(float time)
    {
        canShoot = false;
        yield return new WaitForSeconds(time);
        canShoot = true;
    }
    public void Damage(float damage, Damagable DamagedObject, WeaponController killer)
    {
        DamagedObject.Takedamage(damage, killer);
    }

    public void Scope(bool isScoping)
    {
        scope.enabled = isScoping;
    }

    public void Shoot()
    {
        if (canShoot && isPickedUp)
        {
            if (currentRound > 0)
            {            
                currentRound--;             
                StartCoroutine(SimulateBoolet());
                StartCoroutine(Wait(1 / fireRate));

                if(hasRecoil)
                recoil.DoRecoil();
            }
            else if(!isReloding) 
            {
                StartCoroutine(Reload(reloadTime));
            }
        }
    }
        IEnumerator SimulateBoolet()
        {
            float Pen = penetration;
            float distance = 0;
            GameObject Rocket = Instantiate(rocket);



            Vector3 position = Barel.position;
            Vector3 direction = Barel.forward;
            
            while ( distance < maxdistance)//shot
            {

                Ray ray = new Ray(position, direction);
                RaycastHit hit = new RaycastHit();

                if (Physics.Raycast(ray, out hit, shallSpeed * Time.deltaTime))
                {
               
                   if (type.ToString().StartsWith("He"))
                   {
                    GameObject Explosion = Instantiate(explosion);
                    Explosion.transform.position = hit.point;

                    Destroy(Explosion, 5);
                    Damagable Dmg = hit.collider.GetComponent<Damagable>();
                    if (Dmg != null)
                    {
                        // викликаЇмо основний дамаг дл€ ц≥л≥, куди потрапили
                        Damage(damage, Dmg, firer);
                       
                        break;
                    }

                    // --- вибух ---
                    Collider[] colliders = Physics.OverlapSphere(hit.point, radius);

                    foreach (Collider col in colliders)
                    {

                        Damagable target = col.GetComponent<Damagable>();
                        if (target != null)
                        {

                            // в≥дстань до ц≥л≥
                            float dist = Vector3.Distance(hit.point, col.transform.position);

                            // коеф≥ц≥Їнт зменшенн€ шкоди з в≥дстанню
                            float falloff = 1f - (dist / radius);
                            falloff = Mathf.Clamp01(falloff);

                            // ф≥нальна шкода
                            float finalDamage = explosiveMass * 300 * falloff;
                            Debug.Log($"we have an contact with: {col.name}, damage{finalDamage}, distance: {dist}");

                            Damage(finalDamage, target, firer);

                            //Rigidbody rig = col.GetComponent<Rigidbody>();
                            // if(rig != null && !rig.isKinematic)
                            // {
                            //     Vector3 Direction = hit.point - col.transform.position;
                            //     rig.AddExplosionForce(damage ,Direction);
                            // }
                        }

                    }


                   }

                    if (hit.collider.CompareTag("Armor") && type.ToString() != "He")
                    {
                        //Debug.Log("Armor detected " + hit.collider.name);
                        Vector3 newPos = hit.point + (direction * (Pen / 439));
                        Ray AR = new Ray(newPos, -direction);
                        RaycastHit PenHit = new RaycastHit();

                        if (Physics.Raycast(AR, out PenHit, Pen / 439))
                        {
                            if (PenHit.collider == hit.collider && PenHit.point != newPos)
                            {
                                float thickness = (PenHit.point - hit.point).magnitude * 100;

                                Pen -= thickness;
                                float Dis = (newPos - hit.point).magnitude;
                                Debug.Log($"thickness: {thickness}, Pen left: {Pen}, distance: {Dis}");

                                if (Pen <= 0)
                                    break;
                                position = PenHit.point;
                                continue;

                            }
                            else if (PenHit.collider != hit.collider)
                            {
                                Debug.Log($"{PenHit.collider.name} !=  {hit.collider.name} ");
                                break;
                            }

                        }
                        else
                        {
                            break;
                        }




                    }


                    //якщо це не брон€, може бути ц≥ль
                    Damagable dmg = hit.collider.GetComponent<Damagable>();
                    if (dmg != null)
                    {
                        Damage(damage, dmg, transform.root.GetComponent<WeaponController>());
                        
                        break;
                    }
                 
                }


                direction += Vector3.down * (rotating * Time.deltaTime);
                position += direction.normalized * (shallSpeed * Time.deltaTime);
                distance += direction.normalized.magnitude * (shallSpeed * Time.deltaTime);
                Rocket.transform.position = position;
                Rocket.transform.rotation = Quaternion.LookRotation(direction);
                yield return null;
            }


            Destroy(Rocket);
        }

    public void Takedamage(float damage, WeaponController killer)
    {
        if(damage > 50)
        {
          Health -= damage;
          if(Health <= 0)
          {
             Death(killer);
          }
        }
       
       
    }

    public void Heal(float healing)
    {
       
    }

    public void Death(WeaponController killer)
    {
        Debug.Log($"{killer.name} kriticly damaged {transform.name} of {transform.root.name}");
    }

    public void Getweaponcontroller(WeaponController firer)
    {
        this.firer = firer;
    }

    // Start is called before the first frame update


    // Update is called once per frame


}
