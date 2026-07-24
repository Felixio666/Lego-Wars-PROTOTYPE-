using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementController : MonoBehaviour,Damagable
{ 
[SerializeField] float jumpForce;
    [SerializeField] bool canJump;
    
    [SerializeField] float maxSpeed;//10
    [SerializeField] float sententivity;
    public float MaxHealth;
    float health;
    Rigidbody rb;
    Animator animator;
    bool isOnEarth;
    bool isHealing;


    void Start()
    {
        isOnEarth = true;
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        health = MaxHealth;
       
    }
    public IEnumerator Wait(float time)
    {
        yield return new WaitForSeconds(time);
    }
    public IEnumerator WaitUntilHeal(float time)
    {
        isHealing = true;
        yield return new WaitForSeconds(time);
        Heal(MaxHealth-health);
        isHealing=false;
        
    }

    // Update is called once per frame
    void Update()
    {
       

        float forward = Input.GetAxis("Vertical");
        float sidewards = Input.GetAxis("Horizontal");

        float HorSpeed = new  Vector2(forward, sidewards).magnitude;
        // додаємо рух
      
            transform.Translate( new Vector3(sidewards,0, forward) * HorSpeed * maxSpeed * Time.deltaTime);

       
        animator.SetFloat("x", forward);
        animator.SetFloat("z",sidewards);
        if (isOnEarth && canJump && Input.GetKeyDown(KeyCode.Space)) 
        {
            rb.AddForce((Vector3.up) * jumpForce, ForceMode.Impulse);
        }
        float mouseY = Input.GetAxisRaw("Mouse X"); 
       transform.Rotate(Vector3.up * mouseY * sententivity);



    }
    void Land(bool isOnearth)
    {
        if (isOnearth)
        {
            isOnEarth = true;
        }
        else
        {
            isOnEarth = false;
        }
    }
  

    public void Takedamage(float damage, WeaponController killer)
    {
        health -= damage;
        if (health <= 0)
        {
            Death(killer);
        }
        else if(!isHealing)//якщо корутина не чекає
        {
            StartCoroutine(WaitUntilHeal(10));
            
        }
       
    }

    public void Heal(float healing)
    {
        health += healing;
        isHealing = false;
    }

    public void Death(WeaponController killer)
    {
        Debug.Log(killer.ToString() + " killed " + transform.name);
        Destroy(gameObject);//я хочу щоб персонаж якби ставав мертвим як у шутерах
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        Land(true);
    }
    private void OnCollisionExit(Collision collision)
    {
       
        Land(false);
    }
}
