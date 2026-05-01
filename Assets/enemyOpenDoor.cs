using UnityEngine;

public class enemyOpenDoor : MonoBehaviour
{
    public GameObject door;
    public void noDoor()
    {
        door.GetComponent<Animator>().SetTrigger("shut");
    }
}
