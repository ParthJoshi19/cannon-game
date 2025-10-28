using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("Cannon Settings")]
    public GameObject projectilePrefab;
    public Transform barrelEnd;
    public float shootForce = 15f;
    public float shootInterval = 1.5f;

    private Transform player;

    private void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;

        // Repeatedly fire every interval
        InvokeRepeating(nameof(Fire), 1f, shootInterval);
    }

    private void Update()
    {
        if (!player) return;

        // Find direction to player but ignore vertical (Y) difference
        Vector3 direction = player.position - transform.position;
        direction.y = 0f; // <-- locks X rotation

        // Only rotate horizontally (around Y axis)
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 3f);
        }
    }

    [System.Obsolete]
    private void Fire()
    {
        if (!player || !projectilePrefab || !barrelEnd) return;

        GameObject proj = Instantiate(projectilePrefab, barrelEnd.position, barrelEnd.rotation);
        Rigidbody rb = proj.GetComponent<Rigidbody>();

        rb.velocity = barrelEnd.forward * shootForce;
    }
}
