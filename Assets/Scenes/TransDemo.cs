using System.Collections;
using UnityEngine;

public class CubeTran : MonoBehaviour
{
    // Public variables to control transformations from the Inspector
    public Vector3 translateDirection = Vector3.forward;
    public float translateSpeed = 2.0f;

    public Vector3 rotateAxis = Vector3.up;
    public float rotateSpeed = 30.0f;

    public Vector3 scaleAmount = new Vector3(0.01f, 0.01f, 0.01f);
    public float maxScale = 2.2f;
    private Vector3 initialScale;

    void Start()
    {
        // Store the initial scale to control scaling limits
        initialScale = transform.localScale;
    }

    void Update()
    {
        // 1. Translate the object continuously along one axis
        TransformObject();

        // 2. Rotate the object continuously around one axis
        RotateObject();

        // 3. Scale the object gradually over time with a limit
        ScaleObject();
    }

    // Method to translate the object
    void TransformObject()
    {
        // Move the object using Vector3 and Time.deltaTime for frame‑rate independence
        transform.Translate(translateDirection * translateSpeed * Time.deltaTime);
    }

    // Method to rotate the object
    void RotateObject()
    {
        // Rotate using Vector3 and Time.deltaTime
        transform.Rotate(rotateAxis, rotateSpeed * Time.deltaTime);
    }

    // Method to scale the object with a maximum limit
    void ScaleObject()
    {
        // Check if the current scale is below the maximum allowed
        if (transform.localScale.x < maxScale)
        {
            // Gradually increase the scale using Vector3 and Time.deltaTime
            transform.localScale += scaleAmount * Time.deltaTime;
        }
    }
}