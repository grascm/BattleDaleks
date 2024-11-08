using UnityEngine;

public class Dalek : MonoBehaviour
{
    [SerializeField]
    private Weapon dalekWeapon;
    [SerializeField]
    private Rigidbody2D body;
    [SerializeField]
    private float acceleration;
    [SerializeField]
    private float maxSpeed;
    [SerializeField]
    private float rotateSpeed;

    private float _moveFraction;
    private float _rotateFraction;
    
    private void FixedUpdate()
    {
        body.drag = _moveFraction == 0.0f ? Mathf.Lerp(body.drag, 5, Time.fixedDeltaTime * 3) : 0.1f;
        body.AddForce(transform.up * (acceleration * _moveFraction));

        var forwardSpeed = Mathf.Clamp(Vector2.Dot(transform.up,body.velocity), -maxSpeed, maxSpeed);
        var sidewaySpeed = Vector2.Dot(transform.right, body.velocity);
        sidewaySpeed = Mathf.Lerp(sidewaySpeed, 0.0f, Time.fixedDeltaTime * 3.5f);
        body.velocity = transform.up * forwardSpeed + transform.right * sidewaySpeed;

        body.angularVelocity = rotateSpeed * _rotateFraction * forwardSpeed/maxSpeed;
    }

    public void StartShooting()
    {
        dalekWeapon.StartShooting();
    }
    
    public void EndShooting()
    {
        dalekWeapon.EndShooting();
    }

    public void SetMoveFraction(float fraction)
    {
        _moveFraction = fraction;
    }
    
    public void SetRotationFraction(float fraction)
    {
        _rotateFraction = fraction;
    }
}
