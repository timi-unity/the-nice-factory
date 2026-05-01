using UnityEngine;
using System.Collections;

public class bobinaFinalBoss : MonoBehaviour
{
    public finalBossIA boss;
    public bool active = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("basicDMG"))
        {
            Debug.Log("click");
            if (!active) 
            {
                toggle(true);
                boss.laserDeactivate();
                StartCoroutine(down());
            }            
        }
    }

    public void toggle(bool x)
    {
        active = x;
        foreach (var p in GetComponentsInChildren<Transform>(true))
        {
            if(p != transform)
            p.gameObject.SetActive(x);
        }
    }

    private IEnumerator down()
    {
        yield return new WaitForSeconds(8);
        toggle(false);
    }
}
