using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
public float speed = 15.0f;
    public float rotationSpeed = 100.0f;
    public float verticalInput;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
// Get the user's input
    float verticalInput = Input.GetAxis("Vertical");

    // Move the plane forward at a constant rate (Bug 1 & 2 Fix)
    transform.Translate(Vector3.forward * Time.deltaTime * speed);

    // Tilt the plane up/down based on input (Bug 3 Fix)
    // We use Vector3.right (X-axis) to "pitch" the nose up and down
    transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime * verticalInput);
    }
}
