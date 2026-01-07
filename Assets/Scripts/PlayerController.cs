using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // VARIABLES
    [SerializeField] public int winAmount;
    [SerializeField] public int collectableAmount;
    [SerializeField] public float currentHealth;
    [SerializeField] public float maxHealth;

    [SerializeField] Animator playerAnim;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] UIManager uiManager;
    [Space]
    [SerializeField] Vector2 upwardForce;
    [SerializeField] Vector2 rightwardForce;
    [SerializeField] Vector2 downwardForce;
    [SerializeField] Vector2 leftwardForce;

    void Update()
    {
        MovementLogic();
        DamageHealthOverTime();
    }

    private void FixedUpdate()
    {
        MovementPhysics();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Collectable>())
        {
            if (collision.gameObject.GetComponent<Collectable>().isRefreshment)
            {
                currentHealth += 25;
                if (currentHealth > maxHealth)
                {
                    currentHealth = maxHealth;
                }
            }
            else
            {
                collectableAmount++;
                uiManager.RefreshCollectables();
            }

            collision.gameObject.GetComponent<Collectable>().DestroyCollectable();
        }
    }

    void MovementLogic()
    {
        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                        Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

        playerAnim.SetBool("walk", isMoving);

        

        if (Input.GetKey(KeyCode.W)) 
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (Input.GetKey(KeyCode.S)) 
        {
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else if (Input.GetKey(KeyCode.A)) 
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        else if (Input.GetKey(KeyCode.D)) 
        {
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }
    }

    void MovementPhysics()
    {
        bool isPressingKey = false;

        if (Input.GetKey(KeyCode.W)) { rb.AddForce(upwardForce); isPressingKey = true; }
        if (Input.GetKey(KeyCode.D)) { rb.AddForce(rightwardForce); isPressingKey = true; }
        if (Input.GetKey(KeyCode.S)) { rb.AddForce(downwardForce); isPressingKey = true; }
        if (Input.GetKey(KeyCode.A)) { rb.AddForce(leftwardForce); isPressingKey = true; }

        if (!isPressingKey)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void DamageHealthOverTime()
    {
        if (currentHealth > 0)
        {
            currentHealth -= 10 * Time.deltaTime;
            if (currentHealth <= 0)
            {
                currentHealth = 0;
            }
        }
    }
}