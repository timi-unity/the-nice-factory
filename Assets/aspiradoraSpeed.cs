using UnityEngine;

public class aspiradoraSpeed : MonoBehaviour
{
    public aspiradoraIA aia;
    private string playerTag = "Player";

    private void Start()
    {
        aia.detect = gameObject.GetComponent<BoxCollider2D>();   
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return;
        if (collision.gameObject.CompareTag(playerTag))
        {
            aia.changeSpeed();
        }
    }
}
