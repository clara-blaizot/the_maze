using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 100f;
    public float gravity = -9.81f;
    public float groundCheckDistance = 0.4f;
    public Transform groundCheck; // point sous le joueur
    public LayerMask groundMask;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
    {
    Debug.LogError("CharacterController non trouvé !");
    }
    else
    {
    Debug.Log("CharacterController trouvé ✅");
    }

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {

        Debug.Log("Update actif !");
        // Vérifie si on touche le sol
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // petit reset pour coller au sol
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

         Debug.Log($"h: {h} / v: {v}"); // ➡️ Ajoute cette ligne !

        // Rotation gauche/droite
        transform.Rotate(0, h * rotationSpeed * Time.deltaTime, 0);

        // Déplacement avant/arrière
        Vector3 move = transform.forward * v;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Gravité
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
    if (other.CompareTag("Finish"))
    {
        Debug.Log("Victoire !");
        // Plus tard tu pourras afficher un message UI aussi
    }
    }
}
