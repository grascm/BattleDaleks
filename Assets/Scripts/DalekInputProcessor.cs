using UnityEngine;
using UnityEngine.InputSystem;

public class DalekInputProcessor : MonoBehaviour
{
    public Dalek dalek;
    
    private void OnFire(InputValue val)
    {
        if (val.isPressed)
        {
            dalek.StartShooting();
        }
        else
        {
            dalek.EndShooting();
        }
    }
    
    private void OnMove(InputValue val)
    {
        dalek.SetMoveFraction(val.Get<float>());
    }

    private void OnRotate(InputValue val)
    {
        dalek.SetRotationFraction(val.Get<float>());
    }
}
