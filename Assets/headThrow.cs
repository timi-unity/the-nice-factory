using UnityEngine;

public class headThrow : MonoBehaviour
{
    public GameObject prefabHead;
    public GameObject cabezin=null;
    public Transform cameraTarget;

    private void Start()
    {
        cameraTarget = GameObject.Find("cameraFollow").transform;
    }

    public void spawnHead()
    {
        gameObject.GetComponent<playerManager>().canClick = false;
        gameObject.GetComponent<rocketInRobotScript>().canRockety = false;
        cabezin = Instantiate(prefabHead,gameObject.transform.position,Quaternion.identity);
        cabezin.GetComponent<Rigidbody2D>().linearVelocity = gameObject.GetComponent<Rigidbody2D>().linearVelocity*1.2f;
        cabezin.GetComponent<Rigidbody2D>().angularVelocity = 50;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        cameraTarget.parent = cabezin.transform;

        foreach (var kid in GetComponentsInChildren<SpriteRenderer>())
        {
            kid.enabled = false;
        }
    }

    public void undoHead()
    {
        gameObject.GetComponent<playerManager>().canClick = true;
        gameObject.GetComponent<rocketInRobotScript>().canRockety = true;
        GetComponent<Collider2D>().enabled = true;
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        gameObject.transform.position = new Vector2(cabezin.transform.position.x, cabezin.transform.position.y+1);
        cameraTarget.parent = gameObject.transform;
        cameraTarget.rotation = Quaternion.identity;
        cameraTarget.localPosition = new Vector3(0,0,0);

        foreach (var kid in GetComponentsInChildren<SpriteRenderer>())
        {
            kid.enabled = true;
        }
        Destroy(cabezin);
        cabezin = null;
    }

    private void Update()
    {
        if(cabezin == null && Input.GetKeyDown(KeyCode.Z))
        {
            spawnHead();
        }
        else if (cabezin != null && Input.GetKeyDown(KeyCode.Z) && cabezin.GetComponent<Rigidbody2D>().linearVelocity.magnitude < 0.3f)
        {
            undoHead();
        }
    }
}
