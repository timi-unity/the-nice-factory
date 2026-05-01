using UnityEngine;

public class rocketExplode : MonoBehaviour
{
    public rocketInRobotScript rirs;
    public GameObject owner;
    public Vector2 direction;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return;
        if (collision.gameObject != owner)
        {
            rirs.explode(gameObject.transform.position,direction);
            Destroy(gameObject);
        }        
    }
}
