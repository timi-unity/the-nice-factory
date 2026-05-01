using UnityEngine;

public class playerManager : MonoBehaviour
{
    private Animator an;
    private Animator anEyes;
    private Rigidbody2D rb;
    private Collider2D col;

    public int velocity;
    public float jumpForce;
    public bool touchingFloor;
    public LayerMask floorLayer;
    public float distanciaRaycast = 0.1f;
    private int directionLooking=0; //0Right, 1Left, 2Down, 3Up

    float airTime;
    bool jumped;
    float lastJump;
    //combat
    public GameObject greenRay;
    private float whenClicked;
    private float cdClick=0.6f;
    private KeyCode kc;
    public GameObject prefabExplosion;
    public int clickDMG;
    public bool canClick = true;
    void Start()
    {
        an = gameObject.GetComponent<Animator>();
        rb = gameObject.GetComponent<Rigidbody2D>();
        col = gameObject.GetComponent<Collider2D>();
        anEyes = GameObject.Find("eyes").GetComponent<Animator>();
        greenRay.GetComponent<rayEvent>().pm = gameObject.GetComponent<playerManager>();
    }

    void Update()
    {
        //Debug.Log(((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - (Vector2)gameObject.transform.position).normalized);
        //look
        if (Input.GetKey(KeyCode.W))
        {
            directionLooking = 3;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            directionLooking = 2;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            directionLooking = 0;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            directionLooking = 1;
        }
        /*else
        {
            directionLooking = 3;
        }*/
        //anims
        an.SetInteger("velocity", (int)rb.linearVelocityX * 10);
        anEyes.SetInteger("velocity", (int)rb.linearVelocityX * 10);
        /*an.SetBool("falling", rb.linearVelocity.y < -0.5f);
        //Debug.Log(rb.linearVelocity.y);*/
        
        //movement
        Vector2 origen = new Vector2(transform.position.x, col.bounds.min.y - 0.01f);
        RaycastHit2D hit = Physics2D.Raycast(origen, Vector2.down, distanciaRaycast, floorLayer);
        Debug.DrawRay(origen, Vector2.down * distanciaRaycast, Color.red);
        Debug.Log(rb.linearVelocityY);
        if (hit)
        {
            airTime = 0;
            jumped = false;            
        }
        else
        {
            airTime += Time.deltaTime;
            if(rb.linearVelocityY < 0.2f)
            {
                rb.gravityScale = 4;
            }
        }
        touchingFloor = hit.collider != null;
        
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(new Vector2(velocity * Time.deltaTime, 0));
            upperArm();
        }

        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(new Vector2(-velocity * Time.deltaTime, 0));
            upperArm();
        }

        if (((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))))
        {
            if(!jumped && airTime < 0.2f && Time.time > lastJump+0.5f)
            {
                lastJump = Time.time;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumped = true;
                rb.gravityScale = 2;
            }            
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time > whenClicked + cdClick && canClick)
        {
            whenClicked = Time.time;
            greenRay.gameObject.SetActive(true);
            if(directionLooking == 0)
            {
                greenRay.transform.rotation = Quaternion.Euler(0,0,-30);
            }
            else if(directionLooking == 1)
            {
                greenRay.transform.rotation = Quaternion.Euler(0, 0, -150);
            }
            else if (directionLooking == 2)
            {
                greenRay.transform.rotation = Quaternion.Euler(0, 0, -90);
            }
            else if (directionLooking == 3)
            {
                greenRay.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            greenRay.GetComponent<rayEvent>().dir = directionLooking;
        }

        if(Time.time > whenClicked + cdClick)
        {
            GameObject.Find("antenitaCirculo").GetComponent<SpriteRenderer>().color = Color.green;
        }
        else
        {
            GameObject.Find("antenitaCirculo").GetComponent<SpriteRenderer>().color = new Color32(36,36,36,255);
        }
        
    }

    public void rayExplode(int direction)
    {
        float posX=0;
        float posY = 0;
        if (direction == 0)
        {
            posX = 1.7f;
        }
        else if (direction == 1)
        {
            posX = -1.7f;
        }
        else if(direction == 2)
        {
            posY = -1.7f;
        }
        else if (direction == 3)
        {
            posY = 1.7f*2;
        }
        
        var exp = Instantiate(prefabExplosion, new Vector2(gameObject.transform.position.x + posX,gameObject.transform.position.y + posY), Quaternion.identity);
        exp.GetComponent<basicDamageScript>().dmg = clickDMG;
        exp.GetComponent<basicDamageScript>().owner = gameObject;
        exp.GetComponent<basicDamageScript>().kc = new Vector2(posX,posY)*100;
    }



    private void upperArm()
    {
        GameObject.Find("leftArm").GetComponent<SpriteRenderer>().sortingOrder = 0;
        GameObject.Find("rightArm").GetComponent<SpriteRenderer>().sortingOrder = 0;

        if (rb.linearVelocityX > 0)
        {
            GameObject.Find("leftArm").GetComponent<SpriteRenderer>().sortingOrder = 2;
        }
        else if (rb.linearVelocityX < 0)
        {
            GameObject.Find("rightArm").GetComponent<SpriteRenderer>().sortingOrder = 2;
        }
    }
}
