using UnityEngine;

public class bobindoorScript : MonoBehaviour
{
    GameObject bobina;
    GameObject door;
    void Start()
    {
        bobina = gameObject.transform.Find("bobina").gameObject;
        door = gameObject.transform.Find("door").gameObject;
        bobina.GetComponent<bobinaInBobina>().bds = gameObject.GetComponent<bobindoorScript>();
    }

    public void noDoor()
    {
        door.GetComponent<Animator>().SetTrigger("shut");
    }
}
