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

    [SerializeField]
    private SpriteRenderer coloredBodyRenderer;

    private float _moveFraction;
    private float _rotateFraction;

    public int PlayerIndex { get; set; }


    private void FixedUpdate()
    {
        body.linearDamping = _moveFraction == 0.0f ? Mathf.Lerp(body.linearDamping, 5, Time.fixedDeltaTime * 3) : 0.1f;
        body.AddForce(transform.up * (acceleration * _moveFraction));

        var forwardSpeed = Mathf.Clamp(Vector2.Dot(transform.up,body.linearVelocity), -maxSpeed, maxSpeed);
        var sidewaySpeed = Vector2.Dot(transform.right, body.linearVelocity);
        sidewaySpeed = Mathf.Lerp(sidewaySpeed, 0.0f, Time.fixedDeltaTime * 3.5f);
        body.linearVelocity = transform.up * forwardSpeed + transform.right * sidewaySpeed;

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

    public void SetColor(Color dalekColor)
    {
        coloredBodyRenderer.color = dalekColor;
    }
}
