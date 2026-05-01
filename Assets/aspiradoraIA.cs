using UnityEngine;

public class aspiradoraIA : MonoBehaviour
{
    private string playerTag = "Player";
    public int speed;
    private int direction = -1;
    bool enemyFound = false;
    private Rigidbody2D rb;
    //
    public BoxCollider2D detect;

    

    public void changeSpeed()
    {
        enemyFound = !enemyFound;
        if (enemyFound)
        {
            speed *= 3;
        }
        else
        {
            speed /= 3;
        }
    }

    public void changeDirection()
    {
        direction *= -1;
        detect.offset *= -1;
        gameObject.GetComponent<SpriteRenderer>().flipX = !gameObject.GetComponent<SpriteRenderer>().flipX;
        if (enemyFound)
        {
            changeSpeed();
        }
    }

    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocityX = speed * direction;
        /*if((rb.linearVelocityX < 5 && rb.linearVelocityX > 0) || rb.linearVelocityX > -5 && rb.linearVelocityX < 0)
        {
            rb.AddForce(new Vector2(speed * direction,0));
        }*/
    }
}
