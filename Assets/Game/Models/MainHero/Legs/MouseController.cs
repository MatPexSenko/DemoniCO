using UnityEngine;

public class MouseController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float smoothSpeed = 10f;

    private float slowMouseX;
    private float inputX;
    private float inputZ;

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        slowMouseX = Mathf.Lerp(slowMouseX, mouseX, smoothSpeed * Time.deltaTime);
        inputX = Mathf.Lerp(inputX, horizontal, smoothSpeed * Time.deltaTime);
        inputZ = Mathf.Lerp(inputZ, vertical, smoothSpeed * Time.deltaTime);

        animator.SetFloat("MouseX", slowMouseX);
        animator.SetFloat("InputX", inputX);
        animator.SetFloat("InputZ", inputZ);
    }
}