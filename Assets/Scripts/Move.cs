using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed = 5f; // Move speed
    public float jumpForce = 2f; // Jump force

    private Rigidbody rb;
    private bool isGrounded = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        MoveCube();
    }

    private void MoveCube()
    {
        float x = Input.GetAxis("Horizontal"); // A/D
        float z = Input.GetAxis("Vertical"); // W/S

        Vector3 direction = new Vector3(x, 0, z);
        
        // Jump if cube is on the surface and space is pressed
        // Uncomment if want to jump on every surface
        // Чтобы скрипт PlayerJump работал для всех поверхностей надо для всех них добавить Layer'ы и укзаать их в _groundLayer
        // if (Input.GetKey(KeyCode.Space) && isGrounded)
        // {
        //     rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        //     isGrounded = false;
        // }
        
        transform.position += direction * speed * Time.deltaTime;
    }

    // Every collision -> can jump again
    // void OnCollisionEnter(Collision collision)
    // {
    //     isGrounded = true;
    // }
    // void OnCollisionStay(Collision collision)
    // {
    //     isGrounded = true;
    // }
    // void OnCollisionExit(Collision collision)
    // {
    //     isGrounded = false;
    // }
}