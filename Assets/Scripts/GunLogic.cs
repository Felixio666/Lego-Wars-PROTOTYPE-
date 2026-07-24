using Palmmedia.ReportGenerator.Core.Parser.Analysis;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;



public class GunLogic : MonoBehaviour,Shootable
{
    [Header("Gun Characteristics")]
    [SerializeField] int rounds;
    [SerializeField] float damage;
    [SerializeField] float reloadTime;
    [SerializeField] float fireRate;
    [SerializeField] float penetration;
    [SerializeField] float shootForce;//зроби мені систему віддачі на гармату
    public int RoundsSize;

    [Header("Balistics")]
    [SerializeField] float shallSpeed;
    [SerializeField] int rotating;
    [SerializeField] float maxdistance;

    [Header("Others")]
    [SerializeField] Transform Barel;
    [SerializeField] Camera scope;
    [SerializeField] Material material;
    [SerializeField] bool hasRecoil = false;
    
    List<LineRenderer> lines = new List<LineRenderer>();
    int currentRound;
    WeaponController firer;
    GunRecoil recoil;
    int roundsLeft = 0;
    bool isReloding = false;

    bool ispickedUp = false;
    bool canShoot = true;
    
    void Start()
    { 
        if(hasRecoil)
        recoil = GetComponent<GunRecoil>();

        currentRound = rounds;
        roundsLeft = RoundsSize;
    }
    void Update()
    {
        if (firer != null)
        {
           ispickedUp = true;
            return;
        }
  
        if (transform.root.CompareTag("Player"))
        {
            firer = transform.root.GetComponent<WeaponController>();
            ispickedUp=true;
        }
        else if(firer == null) 
        {
            ispickedUp = false;
        }
       
    }

    // Update is called once per frame
  
   
    public IEnumerator Reload(float time)
    {
       if(roundsLeft > 0)
        {
         isReloding=true;
            yield return new WaitForSeconds(time);
        canShoot = false;
        currentRound = rounds;
        roundsLeft--;
        canShoot = true;
            Debug.Log("end Reloading");
            isReloding = false;
        }
        
    }

    public IEnumerator Wait(float time)
    {
        canShoot = false;
        yield return new WaitForSeconds(time);
        canShoot = true;
    }


    public void Shoot()
    {
        if (canShoot && ispickedUp)
        {
            if (currentRound >0)
            {
            
               currentRound--;
               
                StartCoroutine(SimulateBoolet());
                StartCoroutine( Wait(1/fireRate));
                if(hasRecoil)
                recoil.DoRecoil();
            }
            else if(!isReloding)
            {
                Debug.Log("Start reload");
              StartCoroutine(Reload(reloadTime));
            }
        
        }  
       

    }

    IEnumerator SimulateBoolet()
    {
        float Pen = penetration ; 
        float distance = 0;
        GameObject lineObj = new GameObject("Tracer");
        LineRenderer line = lineObj.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.1f;
        line.endWidth = 0.1f;
        line.material = material;
        line.material.color = Color.red;
        lines.Add(line);
        PenLine penLine = lineObj.AddComponent<PenLine>();
      

        Vector3 position = Barel.position;
        Vector3 direction = Barel.forward; 

        while ( distance < maxdistance)//shot
        {
           
                Ray ray = new Ray(position, direction);
            RaycastHit hit = new RaycastHit();

            if (Physics.Raycast(ray, out hit, shallSpeed * Time.deltaTime))
            {
                if (hit.collider.CompareTag("Armor"))
                {
                    //Debug.Log("Armor detected " + hit.collider.name);
                    Vector3 newPos = hit.point + (direction * (Pen/82));
                    Ray AR = new Ray(newPos, -direction);
                    RaycastHit PenHit = new RaycastHit();

                    if (Physics.Raycast(AR, out PenHit, Pen/82))
                    {
                        if(PenHit.collider ==  hit.collider && PenHit.point != newPos)
                        { 
                            float thickness = (PenHit.point - hit.point).magnitude *100;
                                       
                          Pen -= thickness;
                            float Dis = (newPos - PenHit.point).magnitude;
                            Debug.Log($"thickness: {thickness}, Pen left: {Pen}, distance: {Dis}");

                          if (Pen <= 0)
                            break;
                            position = PenHit.point;
                              continue;

                        }
                        else if(PenHit.collider != hit.collider)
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

                //Якщо це не броня, може бути ціль
                Damagable dmg = hit.collider.GetComponent<Damagable>();
                if (dmg != null)
                {
                    Damage(damage, dmg, firer);
                    
                    break;
                }

            }
            line.SetPosition(0, position);
         line.SetPosition(1, position + direction * (shallSpeed * Time.deltaTime));

         direction += Vector3.down * (rotating * Time.deltaTime);
         position += direction.normalized * (shallSpeed * Time.deltaTime);
         distance += direction.normalized.magnitude * (shallSpeed * Time.deltaTime);
            yield return null;
        }

        
        Destroy(lineObj);
    }
    public void Damage(float damage,Damagable Object,WeaponController killer)
    {
        Object.Takedamage(damage,killer);
    }

    public void Scope(bool isScoping)
    {
     scope.enabled = isScoping;
    }

    public void Getweaponcontroller(WeaponController firer)
    {
        this.firer = firer;
    }




    // Start is called before the first frame update

}
