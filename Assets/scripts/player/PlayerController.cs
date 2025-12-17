using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    InputAction moveAction;
    InputAction upDownAction;
    InputAction fireAction;
    InputAction boomAction;

    [Header("Movement Variables")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 120f;
    [SerializeField] float playerHealth = 100f;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] GameObject blastEffectPrefab;
    [SerializeField] ParticleSystem bulletPrefab;
    [SerializeField] GameObject Boom;
    [SerializeField] private int maxBooms = 5;
    [SerializeField] TextMeshProUGUI boomCountText;
    [SerializeField] Transform firePoint;
    [SerializeField] AudioSource boomSound;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        upDownAction = InputSystem.actions.FindAction("UpDown");
        fireAction = InputSystem.actions.FindAction("jump");
        boomAction = InputSystem.actions.FindAction("RedButton");
        boomCountText.text = "Booms: " + maxBooms.ToString("F0");
    }

    void Update()
    {
        HandleMovement();
        HandleAttack();

    }

    // attacking to enemy
    private void HandleAttack()
    {
        if (playerHealth > 0 && fireAction.triggered && !boomAction.triggered)
        {
            bulletPrefab.Play();

            // Implement attack logic here
        }
        if (playerHealth > 0 && boomAction.triggered)
        {

            ThrowBoom();
        }
    }

    // throwing boom
    private void ThrowBoom()
    {
        if (playerHealth > 0 && maxBooms > 0)
        {
            Instantiate(Boom, firePoint.position + new Vector3(0, -5, 0), firePoint.rotation);
            maxBooms--;
            boomCountText.text = "Booms: " + maxBooms.ToString("F0");
        }
    }

    // movement of player
    private void HandleMovement()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        float upDownInput = upDownAction.ReadValue<float>();

        if (moveInput != Vector2.zero)
        {
            moveSpeed += (10 / 5) * Time.deltaTime;
            moveSpeed = Mathf.Clamp(moveSpeed, 1f, 50f);



        }
        else
        {
            moveSpeed -= (50 / 2) * Time.deltaTime;
            moveSpeed = Mathf.Clamp(moveSpeed, 1f, 50f);

        }



        Vector3 moveDirection =
              transform.forward * moveInput.y
            + transform.right * moveInput.x
            + transform.up * upDownInput;

        transform.position += moveDirection * moveSpeed * Time.deltaTime;
        transform.Rotate(0f, moveInput.x * rotationSpeed * Time.deltaTime, 0f);
    }

    // collision with enemy bullet
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyBullet"))
        {
            playerHealth -= 2f;
            Destroy(other.gameObject);
            healthText.text = "Player Health : " + playerHealth.ToString("F0");
            Instantiate(blastEffectPrefab, other.transform.position, Quaternion.identity);
            boomSound.Play();


            if (playerHealth <= 0f)
            {
                // Handle player death (e.g., reload scene, show game over screen)
                SceneManager.LoadScene(0);
            }
        }
    }
}
