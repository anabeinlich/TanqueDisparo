using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;
    public GameObject projectilePrefab;
    public UIManager ui;   

    private void Update()
    {
        if (ui == null) return;

        float rotX = ui.RotationX;
        float rotY = ui.RotationY;

        transform.localRotation = Quaternion.Euler(rotX, 0f, rotY);
    }

    public void Fire()
    {
        if (projectilePrefab == null || firePoint == null || ui == null) return;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb == null) rb = proj.AddComponent<Rigidbody>();

        rb.mass = ui.Mass;

        Bullet b = proj.GetComponent<Bullet>();
        if (b != null)
        {
            // pasar los datos del tiro
            b.Setup(ui.Force, ui.Mass);
        }

        Vector3 dir = firePoint.up;

        rb.AddForce(dir * ui.Force, ForceMode.Impulse);
    }
}
