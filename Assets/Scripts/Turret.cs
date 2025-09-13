using SmallHedge.SoundManager;
using UnityEngine;

public class Turret : MonoBehaviour,IInteractable
{

    public bool isActive = false;
    public  LayerMask targetLayer;
    public float activationPrice = 10f;

    public float energyPerTick = 20f;       // Amount of energy to add
    public float tickInterval = 2f;         // Time interval in seconds
    private float timer = 0f;
    // Price to activate the turret 
    public void Interact()
    {

        isActive = !isActive; 
        if (isActive)
        {
            if (EnergyManager.Instance.energy >= activationPrice)
            {
                SoundManager.PlaySound(SoundType.power_on, this.gameObject.GetComponent<AudioSource>());
                EnergyManager.Instance.energy -= activationPrice; // Deduct energy
                Debug.Log("Turret activated. Energy remaining: " + EnergyManager.Instance.energy);
            }
            else
            {
                SoundManager.PlaySound(SoundType.error, this.gameObject.GetComponent<AudioSource>());
                Debug.Log("Not enough energy to activate turret.");
                isActive = false; // Deactivate if not enough energy
            }
        }
        else
        {
            EnergyManager.Instance.energy += activationPrice; // Refund energy when deactivated
        }
    }

    [Header("Turret Settings")]
    public float range = 40f;
    public float fireRate = 1f;
    public float bulletForce = 800f;
    public Transform firePoint;

    private float fireCountdown = 0f;


    void ConsumeEnergy(float amount)
    {
        timer += Time.deltaTime;

        if(timer >= tickInterval)
        {
            EnergyManager.Instance.energy -= amount;
            if (EnergyManager.Instance.energy < 0)
            {
                EnergyManager.Instance.energy = 0; // Prevent negative energy
            } 
            timer = 0f;
        }
       
    }

    void Update()
    {
        if (!isActive) return;
        fireCountdown -= Time.deltaTime;


        ConsumeEnergy(energyPerTick); // Consume energy at each tick    

        Debug.DrawLine(transform.position, transform.position + transform.forward * range, Color.green);

        if (fireCountdown <= 0f)
        {
            RaycastHit hit;
            Vector3 halfExtents = new Vector3(1f, 1f, 1f); // tweak the box size
            Quaternion orientation = transform.rotation;

            if (Physics.BoxCast(transform.position, halfExtents, transform.forward, out hit, orientation, range, targetLayer))
            {
                Debug.Log("BoxCast hit: " + hit.collider.name);
 
                if (hit.collider.TryGetComponent(out Ennemy ennemy))
                {
                    Debug.Log("Target detected: " + ennemy.name);
                    Shoot(hit.point);
                    fireCountdown = 1f / fireRate;
                }
            }
        }
    }


    

    void Shoot(Vector3 targetPoint)
    {
        GameObject bulletObj =ObjectPool.Instance.SpawnFromPool(tag: "Bullet", firePoint.position, Quaternion.identity);
        bulletObj.transform.position = firePoint.position;

        Vector3 dir = (targetPoint - firePoint.position).normalized;
        Quaternion lookRot = Quaternion.LookRotation(dir);
        Vector3 euler = lookRot.eulerAngles;
        euler.x = 90f; 
        bulletObj.transform.rotation = Quaternion.Euler(euler);

        Rigidbody rb = bulletObj.GetComponent<Rigidbody>();
        bulletObj.SetActive(true);
        rb.linearVelocity = Vector3.zero; // reset previous velocity if reused
        rb.AddForce((targetPoint - firePoint.position).normalized * bulletForce);
        SoundManager.PlaySound(SoundType.shooting,this.gameObject.GetComponent<AudioSource>());
    }
}
