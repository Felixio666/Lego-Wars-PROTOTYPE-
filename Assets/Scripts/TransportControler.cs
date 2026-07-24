using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransportControler : MonoBehaviour
{
    [Header("TankParticles")]
    [SerializeField] List<Transform> TGuns = new List<Transform>();
    [SerializeField] List<TurretController> turrets = new List<TurretController>();
    [SerializeField] List<KeyCode> shootKeys = new List<KeyCode>();
    public Transform Camera;
   
    private List<Shootable> guns = new List<Shootable>();
    Camera scope;
    Camera VecicleCamera;//я хочу отримати координати куди дивиться камера
    public WeaponController driver;

    [Header("Moduls")]
    [SerializeField] Modul Heart;
    [SerializeField] Modul Wheels;
    [SerializeField] Rigidbody vorWheels;
    [SerializeField] List<Transform> r;

    [Header("VecicleParametrs")]
    [SerializeField] float sententivity;
    [SerializeField] float maxforwardSpeed;
    [SerializeField] float maxbackwardsSpeed;
    [SerializeField] float rotationSpeed;
   
    
    public bool isControled;
    public bool canride = true;
    float mouseX = 0;
    float mouseY = 0;



    // Start is called before the first frame update
    void Start()
    {
        guns.Clear();
        foreach(Transform t in TGuns)
        {
            guns.Add(t.GetComponent<Shootable>());
            t.GetComponent<GunRecoil>().enabled = true;
        }
        
        shootKeys.Add(KeyCode.Mouse0);
        shootKeys.Add(KeyCode.Space);
        VecicleCamera = Camera.GetComponentInChildren<Camera>();
        scope = turrets[0].GetComponentInChildren<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Heart.health <= 0)
        {
            isControled = false;
            canride = false;
            return;
        }
          


        VecicleCamera.enabled = isControled;
        if (!isControled) return;

        mouseX += Input.GetAxisRaw("Mouse X") * sententivity;
        mouseY += Input.GetAxisRaw("Mouse Y") * sententivity;
        mouseY = Mathf.Clamp(mouseY, -80f, 80f); // щоб камера не переверталася
        
        Camera.localRotation = Quaternion.Euler(-mouseY, mouseX, 0);

        foreach (TurretController t in turrets)
        {
            if (t != null)
                t.targetPosition = new Vector3(-mouseY, mouseX, 0);
          
        }
        foreach (Shootable gun in guns)
        {
            gun.Getweaponcontroller(driver);
        }
        for (int i = 0; i < guns.Count; i++)
        {
            if (Input.GetKey(shootKeys[i]))
            {
               
                Shoot(guns[i]);
            }
        }
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            Scope(true);

        }
        else if (Input.GetKeyUp(KeyCode.Mouse1))
        {
            Scope(false);
        }
        float damageFactor = Wheels.health / Wheels.maxHealth;
        float forward = Input.GetAxis("Vertical");
        float sideward = Input.GetAxis("Horizontal");
        float speed = (forward >= 0) ? maxforwardSpeed : maxbackwardsSpeed;

        transform.position += transform.forward * speed * forward * damageFactor * Time.deltaTime ;
        transform.Rotate(Vector3.up * sideward * rotationSpeed * damageFactor * Time.deltaTime);


    }
    void Shoot(Shootable gun)
    {
        if (gun != null)
        {
            gun.Shoot();
        }
    }
    void Scope(bool Enabled)
    {
        scope.enabled = Enabled;
    }
}
