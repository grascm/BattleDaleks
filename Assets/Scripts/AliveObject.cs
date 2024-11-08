using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AliveObject : MonoBehaviour
{
    [SerializeField]
    private float healthPoints;

    public void Damage(float val)
    {
        healthPoints -= val;
        if (healthPoints < 0.0f)
        {
            Destroy(gameObject);
        }
    }
}
