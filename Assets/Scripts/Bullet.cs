using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Environment"))
            Destroy(gameObject);
        if (other.gameObject.CompareTag("PlayerVisuals"))
        {
            other.gameObject.GetComponentInParent<PlayerAnimations>().PlayHurtAnimation();
            other.gameObject.GetComponentInParent<PlayerHealth>().LoseHealth(5);
            Destroy(gameObject);
        }
    }
}
