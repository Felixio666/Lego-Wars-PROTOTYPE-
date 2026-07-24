using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class WeaponController : MonoBehaviour
{
    Shootable weapon;
   [SerializeField] Transform weaponSocket;
    public Camera sight;
    [SerializeField] float sententivity;
    public Vector2 recoilamount = Vector2.zero;
    Animator animator;
    bool isScoping=false;
    bool isShooting = false;
    int selectedWeapon = 0;
    Transform avaibleGun;
    public float minY = -80f;
    public float maxY = 80f;
    private float rotationX = 0f;
    private float rotationY = 0f;
    bool isRiding = false;
    Transform canRide;
    bool isriding = false;
    

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        
        UnityEngine.Cursor.lockState = CursorLockMode.Locked; // зафіксувати в центрі
    }

    // Update is called once per frame
   
    public void Update()
    {//weaponrotation
        rotationY = weaponSocket.root.rotation.eulerAngles.y + recoilamount.y;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnityEngine.Cursor.lockState = CursorLockMode.None;
        }
        if(Input.GetKeyDown(KeyCode.Delete))
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        }

        if(weaponSocket.childCount!=0)
         weapon = weaponSocket.GetChild(selectedWeapon).GetComponent<Shootable>();

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if(avaibleGun != null)
            {
              Take(avaibleGun);
            }
            else if(canRide != null)
            {
              
                isRiding = true;
                Ride(canRide);
            }
            

          
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            if (avaibleGun != null)
            {
               Fall(avaibleGun);
            }
            else if (canRide != null)
            {
              
                isRiding = false;
                unRide(canRide);
            }
        }


        float mouseY = -Input.GetAxisRaw("Mouse Y") * sententivity;

        // додаємо і обмежуємо
        rotationX += mouseY - recoilamount.x;
        recoilamount = Vector2.zero;
        rotationX = Mathf.Clamp(rotationX, minY, maxY);

        // застосовуємо кут (без стрибків 0/360)
        sight.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        weaponSocket.rotation = Quaternion.Euler(rotationX, rotationY, 0);
        if (weapon == null || isriding)//weaponcontroll
        {
            return;
        }
 
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if(!isScoping)
            {
                //rotationY -= 90;
                //sight.transform.Rotate(Vector3.down * 90);

            }
 

            isShooting = true;
        }
        if (Input.GetKey(KeyCode.Mouse0)) 
        {
            animator.SetBool("isShooting", true);
            weapon.Shoot();
            isShooting = true;
        }
        else if(Input.GetKeyUp(KeyCode.Mouse0)) 
        {
            if(!isScoping)
            {
                //rotationY += 90;
                //sight.transform.Rotate(Vector3.up * 90);
            }
 

            isShooting = false;

        }

        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            
 

            isScoping = true;
        }
        if (Input.GetKey(KeyCode.Mouse1))
        {
            animator.SetBool("isShooting", true);
            isScoping = true;
            weapon.Scope(true);
        }
        else if (Input.GetKeyUp(KeyCode.Mouse1))
        { 
            if (!isShooting)
            {
                //rotationY += 90;
                //sight.transform.Rotate(Vector3.up * 90);
            }


            weapon.Scope(false);
            isScoping = false;

        }

        if(!isShooting && !isScoping)
            animator.SetBool("isShooting", false);
    }
    private void OnCollisionEnter(Collision collision)
    {
         if (collision.transform.root.GetComponent<TransportControler>() != null && !isRiding)
        {
           
            canRide = collision.transform.root;


        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.root.GetComponent<TransportControler>() != null && isRiding)
        {
           
            canRide = null;
            
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
      
        if (collision.gameObject.GetComponent<Shootable>() != null && collision.transform.root == collision.transform)
        { 
           
            avaibleGun = collision.transform;
        
        }
       
    }
    private void OnTriggerExit(Collider collision)
    {
       
        if (collision.gameObject.GetComponent<Shootable>() != null && collision.transform.root == collision.transform)
        {
           
            avaibleGun = null;

        }
       
    }
    void Take(Transform gun)
    {  
        gun.SetParent(weaponSocket,true);
        gun.SetAsLastSibling();

        gun.localPosition = Vector3.zero;
        gun.localRotation = Quaternion.Euler(Vector3.zero);

        gun.GetComponent<BoxCollider>().enabled = false;
        gun.GetComponent<GunRecoil>().enabled = true;
        gun.GetComponent<GunRecoil>().EnableRecoil(this);

    }
    void Fall(Transform gun)
    {
        avaibleGun = null;
        gun.SetParent(null, true);
        gun.GetComponent<BoxCollider>().enabled = true;
        gun.GetComponent<GunRecoil>().enabled = false;

        Ray ray = new Ray(gun.position, Vector3.down);
        RaycastHit hit = new RaycastHit();

        if(Physics.Raycast(ray, out hit,2))
        {
          gun.transform.position = hit.point;
           
        }
        else
        {
            gun.transform.position -= Vector3.down * 3;
        }


    }


   void Ride(Transform wecicle)
    {
        if(wecicle.GetComponent<TransportControler>().canride == true)
        {
         isriding = true;
         transform.SetParent(wecicle, true);
         transform.GetComponent<CapsuleCollider>().enabled = false;
       
         sight.enabled = false;
         wecicle.GetComponent<TransportControler>().isControled = true;
         wecicle.GetComponent<TransportControler>().driver = this;
         transform.localPosition = Vector3.down * 10;
        }
        Debug.Log(wecicle.GetComponent<TransportControler>().canride);
        
    }
    void unRide(Transform wecicle)
    {
        canRide = null;
        isriding = false;
        transform.SetParent(null,true);
        transform.GetComponent<CapsuleCollider>().enabled = true;
       
        wecicle.GetComponent<TransportControler>().isControled = false;
        transform.position = Vector3.up + wecicle.position;
        sight.enabled = true;
    }
}
