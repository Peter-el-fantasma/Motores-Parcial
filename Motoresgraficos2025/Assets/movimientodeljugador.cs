using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerControllerFlappy : MonoBehaviour
{
    public float flapForce = 7f;
    public float forwardSpeed = 5f;

    private Rigidbody rb;
    private Camera playerCamera;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            playerCamera.transform.localPosition = new Vector3(0, 0.5f, 0);
            playerCamera.transform.localRotation = Quaternion.identity;
        }
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.velocity;
        velocity.z = forwardSpeed;
        rb.velocity = velocity;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * flapForce, ForceMode.Impulse);
        }
    }

    // ✅ Choca con el piso u otros objetos físicos
    private void OnCollisionEnter(Collision collision)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ✅ Entra en un trigger (como el aro)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ring"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
