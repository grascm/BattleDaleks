using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    private Transform shootingPoint;
    [SerializeField]
    private GameObject weaponRayPrefab;
    [SerializeField]
    private float raySpeed;
    [SerializeField] 
    private LayerMask layerMask;
    [SerializeField] 
    private float dps;

    private WeaponRay _currentRay;
    
    public void StartShooting()
    {
        if (_currentRay != null) EndShooting();

        var weaponRayObject = Instantiate(weaponRayPrefab, shootingPoint);
        _currentRay = weaponRayObject.GetComponent<WeaponRay>();
        _currentRay.StartEmitting(shootingPoint, raySpeed, layerMask, dps);
    }

    public void EndShooting()
    {
        _currentRay.StopEmitting();
        _currentRay = null;
    }

    public void SetMyTeamLayer(int myLayer)
    {
        layerMask = ~(1 << myLayer);
    }
}
