using UnityEngine;

public class player : MonoBehaviour
{
    public float jumpSpeed = 8f;
    public float gravity = 20f;
    public float speed = 5;

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    public MeshRenderer mat;

    private Color originalColor;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        mat = GetComponent<MeshRenderer>();

        originalColor = mat.material.color;
    }

    // Update is called once per frame
    void Update()
    {
        if (controller.isGrounded)
        {
            moveDirection.y = 0;

            mat.material.color = Color.green;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpSpeed;
            }
        }
        else
        {
            mat.material.color = originalColor;
        }
        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);
    }
}
