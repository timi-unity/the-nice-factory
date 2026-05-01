using UnityEngine;

public class girarBrazo : MonoBehaviour
{
    bool needToMove = true;
    public Animator an;
    //
    Vector2 dir, posMouse, posEscoba;
    [Range(0.1f,3)]
    public float rayMovement;
    public playerManager pm;
    public GameObject hand;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.E))
        {
            hand.SetActive(true);
            turnArm();
            needToMove = true;
        }
        else
        {
            gameObject.transform.localPosition = new Vector2(0.505f, gameObject.transform.localPosition.y);
            an.enabled = true;
            needToMove = false;
            hand.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            pm.velocity /= 25;
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            pm.velocity *= 25;
        }
    }

    public void turnArm()
    {        
        gameObject.GetComponent<SpriteRenderer>().sortingOrder = 3;
        gameObject.transform.localPosition = new Vector2(0.4f, gameObject.transform.localPosition.y);
        an.enabled = false;
        posEscoba = gameObject.transform.position;
        posMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dir = (posMouse - posEscoba).normalized;
        float angle = (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg) + 90;
        Debug.Log(angle);
        gameObject.transform.rotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(transform.eulerAngles.z, angle, (720 * Time.deltaTime / 360f) * rayMovement));
    }
}
