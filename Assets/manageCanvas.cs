using UnityEngine;

public class manageCanvas : MonoBehaviour
{
    public GameObject hp, cd;
    public rocketInRobotScript rir;
    public lifeAndCombatScript lac;

    private void Start()
    {
        rir = GameObject.Find("robot").GetComponent<rocketInRobotScript>();
        lac = GameObject.Find("robot").GetComponent<lifeAndCombatScript>();
    }

    private void Update()
    {
        float h = (float)lac.health;
        hp.transform.localScale = new Vector2((h/100f),1);
        if(rir.timeRocket+3 -Time.time >= 0)
        cd.transform.localScale = new Vector2(((rir.timeRocket + 3 - Time.time))/3f, 1);
    }
}
