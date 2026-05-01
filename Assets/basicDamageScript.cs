using UnityEngine;

public class basicDamageScript : MonoBehaviour
{
    public int dmg;
    public GameObject owner;
    public Vector2 kc;
    private ParticleSystem ps;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<lifeAndCombatScript>(out lifeAndCombatScript enemy) && collision.gameObject != owner)
        {
            enemy.takeDmg(dmg,gameObject,kc);
        }
    }

    private void Start()
    {
        ps = gameObject.GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        if (ps != null)
        {
            if (!ps.isPlaying)
            {
                Destroy(gameObject);
            }
        }
    }
}
