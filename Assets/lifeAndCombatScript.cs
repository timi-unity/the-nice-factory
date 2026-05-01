using UnityEngine;
using UnityEngine.SceneManagement;

public class lifeAndCombatScript : MonoBehaviour
{
    public int health = 1;
    public int contactDamage = 0;
    public bool enemy = true;
    //
    private float lastDamageRecieved;
    public GameObject whoDamagedMe;
    public GameObject dieObject = null;

    public void takeDmg(int dmg,GameObject attacker,Vector2 knockback)
    {
        if(attacker != whoDamagedMe || whoDamagedMe == null)
        {
            lastDamageRecieved = Time.time;
            health -= dmg;
            gameObject.GetComponent<Rigidbody2D>().AddForce(knockback);
            checkIfAlive();
            colorChange(Color.red);
        }       
    }

    private void checkIfAlive()
    {
        if (health <= 0)
        {
            die();
        }
    }

    private void die()
    {
        if (enemy && gameObject.TryGetComponent<enemyOpenDoor>(out var a))
        {            
            a.noDoor();
        }
        if (dieObject != null)
        {
            Instantiate(dieObject, transform.position, Quaternion.identity);
        }
        if (!enemy)
        {
            SceneManager.LoadScene("game");
        }
        Destroy(gameObject);
    }

    private void colorChange(Color colour)
    {
        foreach (var color in gameObject.GetComponentsInChildren<SpriteRenderer>())
        {
            if(color.gameObject.tag != "noColor")
            {
                color.color = colour;
            }            
        }
    }

    private void Update()
    {
        if (Time.time > lastDamageRecieved + 0.1f)
        {
            colorChange(Color.white);            
        }

        if (Time.time > lastDamageRecieved + 0.4f)
        {            
            whoDamagedMe = null;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent<lifeAndCombatScript>(out lifeAndCombatScript enemy) && contactDamage != 0)
        {
            enemy.takeDmg(contactDamage,gameObject,Vector2.zero);
            enemy.whoDamagedMe = gameObject;
        }
    }
        
  }      

