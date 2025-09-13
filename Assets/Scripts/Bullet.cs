using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f;
    private float timer;

    void OnEnable()
    {
        timer = 0f;
    }

    private void OnCollisionEnter(Collision collision)
    {
       /* if( collision.gameObject.CompareTag("Wall"))
        {
            gameObject.SetActive(false);
            ObjectPool.Instance.ReturnToPool("Bullet", gameObject); // Return to pool on collision
        }*/
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            gameObject.SetActive(false);
            ObjectPool.Instance.ReturnToPool("Bullet",gameObject); // Return to pool after lifetime
        }
    }

  
}
