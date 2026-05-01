using UnityEngine;
using System.Collections;

public class rocketInRobotScript : MonoBehaviour
{
    public int charges = 1;
    public float specialCD = 0.5f;
    public int dmg = 60;
    public GameObject prefabRocket;
    public GameObject prefabExplosion;
    private int speed = 7;
    public bool canRockety = true;
    public float timeRocket=0;

    public void shootRocket()
    {
        Vector2 pos = gameObject.transform.position;
        Vector2 direction = ((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - pos).normalized;
        var rocket = Instantiate(prefabRocket,pos, Quaternion.Euler(0,0,Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg-90));
        rocket.GetComponent<Rigidbody2D>().linearVelocity = direction*speed;
        rocket.GetComponent<rocketExplode>().rirs = gameObject.GetComponent<rocketInRobotScript>();
        rocket.GetComponent<rocketExplode>().owner = gameObject;
        rocket.GetComponent<rocketExplode>().direction = direction;
        charges--;
    }

    public void explode(Vector2 pos, Vector2 dir)
    {
        var exp = Instantiate(prefabExplosion,pos,Quaternion.identity);
        exp.GetComponent<basicDamageScript>().dmg = dmg;
        exp.GetComponent<basicDamageScript>().owner = gameObject;
        exp.GetComponent<basicDamageScript>().kc = dir * 50;
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && charges > 0 && canRockety)
        {
            shootRocket();
            StartCoroutine(cooldown(3));
            timeRocket = Time.time;
        }
    }

    private IEnumerator cooldown(float time)
    {
        canRockety = false;
        yield return new WaitForSeconds(time);
        canRockety = true;
    }
}
