using SmallHedge.SoundManager;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ennemy : MonoBehaviour
{
    public List<WayPoint> waypoints;
    public List<WayPoint> currentPath = new List<WayPoint>(); // Current path for the enemy to follow
    private int currentWaypointIndex = 0;

    public float moveSpeed = 2f; // Speed at which the enemy moves
    public float reachThreshold = 0.1f; // Distance to consider as "reached" a waypoint
    public float speed = 2f;
    private Animator animator; // Animator component for animations
    bool isMoving = false;  
    private bool colided = false;
    private bool isAttacking = false;
    public int lane = 0; // Lane number for the enemy   
    public EnnemySpawner ennemySpawner;


    [Header("Health")]
    public float maxHealth = 2f;
    private float currentHealth;

    public GameObject explosion;

    private float collisionTimer = 0f;
    public float maxCollisionTime = 3f;
    private bool ignoreCollision = false;
    private bool isDead = false; // Flag to check if the enemy is dead

    public int side = 0; // Side of the lane (0 for left, 1 for right)

    public float attackCooldown = 1f; // 1 second between attacks
    private float lastAttackTime = 0f;


    private IITarget target; // Interface for interactable targets
    private void Update()
    {

        if(isDead)
            return; // If the enemy is dead, skip the update
        if (colided && !ignoreCollision)
        {
            collisionTimer += Time.deltaTime;
            if (collisionTimer >= maxCollisionTime)
            {
                ignoreCollision = true;
                Debug.Log("Enemy is ignoring collision due to timeout.");
            }
        }
        else
        {
            collisionTimer = 0f;
        }
        if (isAttacking && (target == null || !targetIsActive()))
        {
            StopAttacking();
        }

        FollowPath();
        Attack();

    }
    bool targetIsActive()
    {
        return target is MonoBehaviour mb && mb.gameObject.activeInHierarchy;
    }


    void StopAttacking()
    {
        isAttacking = false;
        target = null;
        animator.SetBool("IsAttacking", false);
        isMoving = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ennemy"))
        {
            if(other.GetComponent<Ennemy>().lane == lane && other.GetComponent<Ennemy>().side == side)  
            {
                colided = true;
                Debug.Log("Collided with another enemy: " + other.name);
            }
            
             // Set the flag to true when colliding with another enemy
        }
        if(other.CompareTag("Target"))
        {
            isAttacking = true; 
            target = other.GetComponent<IITarget>();
            Debug.Log("Target detected: " + other.name);
            isMoving = false; // Stop moving when a target is detected
            RotateTowards(other.transform.position);
            
        }
        if (other.CompareTag("Trap"))
        {
            Die();
        }
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(1f); // Or get damage from bullet script if needed
            ObjectPool.Instance.ReturnToPool("Bullet", other.gameObject);
        }

        if(other.CompareTag("MainMenu"))
        {
            ObjectPool.Instance.ReturnToPool("Ennemy", gameObject);
            ennemySpawner.OnDestroyEnnemy(this);
            this.gameObject.SetActive(false);
        }
    }
  
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ennemy"))
        {
            if (other.GetComponent<Ennemy>().lane == lane && other.GetComponent<Ennemy>().side == side)
            {
                colided = false;
                ignoreCollision = false; // reset ignoring when they are free again
            }
        }

        if (other.CompareTag("Target"))
        {
            Debug.Log("Target exited: " + other.name);
            isAttacking = false; // Reset attacking state when exiting the target
            animator.SetBool("IsAttacking", false); // Reset attack animation
            target = null; // Clear the target reference
            isMoving = true; // Resume moving when no target is detected
        }
    }
    

    void FollowPath()
    {
        if ((colided && !ignoreCollision) || isAttacking)
        {
            isMoving = false;
            animator.SetBool("IsWalking", isMoving);
            return;// Stop moving if collided with another enemy or attacking
        }
            
        // If collided, do not follow the path
        isMoving = true;
        Debug.Log("FollowPath called");
        if (currentPath.Count == 0 || currentWaypointIndex >= currentPath.Count)
            return;

        Transform targetWaypoint = currentPath[currentWaypointIndex].transform;

        if (targetWaypoint == null)
            return;

        Vector3 currentPosition = transform.position;
        Vector3 targetPosition = new Vector3(targetWaypoint.position.x, currentPosition.y, targetWaypoint.position.z);
        RotateTowards(targetPosition);

        transform.position = Vector3.MoveTowards(currentPosition, targetPosition, moveSpeed * Time.deltaTime);
        isMoving = true;
        // Check if close enough to go to next waypoint
        float distance = Vector3.Distance(new Vector3(currentPosition.x, 0f, currentPosition.z), new Vector3(targetWaypoint.position.x, 0f, targetWaypoint.position.z));
       
        animator.SetBool("IsWalking", isMoving);
        if (distance <= reachThreshold)
        {
            if (currentPath[currentWaypointIndex].isFinal)
            {
                isMoving = false;
                animator.SetBool("IsWalking", isMoving);
                return; // Stop moving if it's the final waypoint
            }
            currentWaypointIndex++;
        }
        
    }
    void RotateTowards(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * speed);
    }
    void Attack()
    {
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            if (target != null)
            {
                animator.SetBool("IsAttacking", true);
                target.Reaction(); // Call door damage
                lastAttackTime = Time.time; // Reset cooldown timer
            }
        }
    }
    IEnumerator FlashRed()
    {
        Renderer rend = GetComponentInChildren<Renderer>(); // or meshRenderer
        Color original = rend.material.color;
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        rend.material.color = original;
    }
    public void Initialize()
    {
        ennemySpawner = GetComponentInParent<EnnemySpawner>(); 
        waypoints = ennemySpawner.waypoints; // Get waypoints from the spawner  
        animator = GetComponent<Animator>();
        isMoving = false;
        isAttacking = false;
        currentWaypointIndex = 0;
        currentPath.Clear();
        currentHealth = maxHealth;
        isDead = false;

        // Filter waypoints by lane
        List<WayPoint> filtered = new List<WayPoint>();
        foreach (WayPoint waypoint in waypoints)
        {
            if (waypoint.lane == lane)
                filtered.Add(waypoint);
        }

        
        filtered.Sort((a, b) => a.order.CompareTo(b.order));

        currentPath = filtered;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return; // Prevent multiple calls to Die
        isDead = true; // Set the dead flag to true
        isMoving = false;
        isAttacking = false;
        GameManager.Instance.AddScore(10f);
        EnergyManager.Instance.energy += 5f;
        animator.SetTrigger("Die");
        

        StartCoroutine(HandleDeath());
    }
    private IEnumerator HandleDeath()
    {
        SoundManager.PlaySound(SoundType.dying, GetComponent<AudioSource>(), 1f);
        float delay = 1f; // Adjust based on your animation length
        yield return new WaitForSeconds(delay);
        Instantiate(explosion, transform.position, Quaternion.identity);  
        this.transform.SetParent(null); // Detach from parent
        ObjectPool.Instance.ReturnToPool("Ennemy", gameObject);
        ennemySpawner.OnDestroyEnnemy(this);

    }



}
