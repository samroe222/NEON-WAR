using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float robotSpeed = 5f;
    public float carSpeed = 10f;
    public float jumpHeight = 1.8f;
    public float gravity = -22f;
    public Vector2 MoveInput { get; set; }
    CharacterController controller;
    Vector3 verticalVelocity;
    Transform cam;

    void Awake() { controller = GetComponent<CharacterController>(); }
    void Start() { if (Camera.main) cam = Camera.main.transform; }

    void Update()
    {
        Vector3 f = cam ? cam.forward : Vector3.forward;
        Vector3 r = cam ? cam.right : Vector3.right;
        f.y = 0; r.y = 0; f.Normalize(); r.Normalize();
        Vector3 dir = f * MoveInput.y + r * MoveInput.x;
        dir = Vector3.ClampMagnitude(dir, 1f);
        float speed = GetComponent<TransformSystem>() && GetComponent<TransformSystem>().IsCar ? carSpeed : robotSpeed;
        controller.Move(dir * speed * Time.deltaTime);
        if (dir.sqrMagnitude > .02f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12f * Time.deltaTime);
        if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (controller.isGrounded) verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
