using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class finalBossIA : MonoBehaviour
{
    private string playerTag = "Player";
    public int speed;
    private int direction = -1;
    private Rigidbody2D rb;
    //
    public BoxCollider2D detect;
    public GameObject laser;
    public bool lasering = false;
    private float laserDown = 0;

    public void changeDirection()
    {
        direction *= -1;
        detect.offset = new Vector2(-detect.offset.x,0);
        gameObject.GetComponent<SpriteRenderer>().flipX = !gameObject.GetComponent<SpriteRenderer>().flipX;        
    }

    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocityX = speed * direction;      
        if(Time.time > laserDown + 3)
        {
            laserActivate();
        }
    }

    private void laserActivate()
    {
        if (!lasering)
        {
            lasering = true;
            StartCoroutine(laserTime());
        }
    }

    public void laserDeactivate()
    {
        lasering = false;
        laser.SetActive(false);
        laserDown = Time.time;
    }

    private IEnumerator laserTime()
    {
        laser.GetComponent<Collider2D>().enabled = false;
        laser.GetComponent<SpriteRenderer>().color = new Color32(255,0,0,100);
        laser.SetActive(true);
        yield return new WaitForSeconds(1);
        laser.GetComponent<Collider2D>().enabled = true;
        laser.GetComponent<SpriteRenderer>().color = new Color32(255, 0, 0, 255);        
    }
}
