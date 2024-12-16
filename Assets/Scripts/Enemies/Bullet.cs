using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private int dmg;
    private float time = 0f;
    private void Update()
    {
        time += Time.deltaTime;
        if (time > 5f)
            Destroy(gameObject);
    }
    public void ModdifyDamage(int _dmg)
    {
        dmg = _dmg;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Environment"))
            Destroy(gameObject);
        if (other.gameObject.CompareTag("PlayerVisuals"))
        {
            other.gameObject.GetComponentInParent<PlayerAnimations>().PlayHurtAnimation();
            other.gameObject.GetComponentInParent<PlayerHealth>().LoseHealth(dmg);
            Destroy(gameObject);
        }
    }
}
