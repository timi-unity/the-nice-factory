using UnityEngine;

public class aspiradoraChangeSide : MonoBehaviour
{
    public aspiradoraIA aia;
    private string playerTag = "Player";
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return;
        if (!collision.gameObject.CompareTag(playerTag))
        {
            aia.changeDirection();
            gameObject.GetComponent<BoxCollider2D>().offset *= -1;
        }        
    }
}
