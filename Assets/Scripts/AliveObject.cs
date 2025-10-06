using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AliveObject : MonoBehaviour
{
    [SerializeField]
    private float maxHealthPoints;

    public float MaxHealthPoints { get { return maxHealthPoints; } }
    public float CurrentHealthPoints { get; private set; }

    public void Start()
    {
        CurrentHealthPoints = maxHealthPoints;
    }

    public void Damage(float val)
    {
        CurrentHealthPoints -= val;
        if (CurrentHealthPoints <= 0.0f)
        {
            Destroy(gameObject);
        }
    }


    public void Heal(float val)
    {
        CurrentHealthPoints += val;
        if (CurrentHealthPoints > MaxHealthPoints)
        {
            CurrentHealthPoints = MaxHealthPoints;
        }
    }
}
