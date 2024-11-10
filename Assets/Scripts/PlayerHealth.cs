using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using static Unity.Burst.Intrinsics.X86.Avx;

public class PlayerHealth : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private int maxHealth;

    private TextMeshProUGUI text;
    private GameObject tmp;
    private int health;

    private void Awake()
    {
        health = maxHealth;
        tmp = GameObject.Find("Health Display Text");
        text = tmp.GetComponent<TextMeshProUGUI>();
    }
    private void Update()
    {
        DisplayHealth();
    }
    private void DisplayHealth()
    {
        text.text = "Health " + health.ToString() + " / "+ maxHealth.ToString();
    }
    public void LoseHealth(int dmg)
    {
        health -= dmg; 
        if (health <= 0)
        {
            health = 0;
            GameManager.main.Defeat();
        }
    }
}
