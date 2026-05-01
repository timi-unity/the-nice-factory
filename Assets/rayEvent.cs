using UnityEngine;

public class rayEvent : MonoBehaviour
{
    public playerManager pm;
    public int dir;
   public void explode()
    {
        pm.rayExplode(dir);
        gameObject.SetActive(false);
    }
}
