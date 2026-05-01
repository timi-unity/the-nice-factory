using UnityEngine;

public class startBoss : MonoBehaviour
{
    public GameObject x, y, z;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            x.SetActive(true);
            y.SetActive(true);
            z.SetActive(true);
            Destroy(gameObject);
        }
    }
}
