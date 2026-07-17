using UnityEngine;

public class BossController : MonoBehaviour
{
    public float moveSpeed = 6f;

    private CharacterController controller;

    private Camera cam;


    private void Start()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main;
    }


    private void Update()
    {
        Move();
    }


    private void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");


        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;


        forward.y = 0;
        right.y = 0;


        forward.Normalize();
        right.Normalize();


        Vector3 direction =
            forward * v +
            right * h;


        controller.Move(
            direction.normalized *
            moveSpeed *
            Time.deltaTime);
    }
}