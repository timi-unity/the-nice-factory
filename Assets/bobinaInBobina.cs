using UnityEngine;

public class bobinaInBobina : MonoBehaviour
{
    public bobindoorScript bds;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("basicDMG"))
        {
            Debug.Log("click");
            foreach (var p in GetComponentsInChildren<Transform>(true))
            {
                p.gameObject.SetActive(true);
            }
            bds.noDoor();
        }
    }
}
