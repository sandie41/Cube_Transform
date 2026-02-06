using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeTransformations : MonoBehaviour
{
    // Public transformation variables that can be modified in the Inspector
    public Vector3 translationSpeed = new Vector3(1.0f, 0, 0); // Translation along the X-axis
    public float rotationSpeed = 30.30f;                        // Rotation around the Y-axis
    public float scaleFactor = 0.01f;                          // Gradual scaling factor
    public float maxScale = 3.3f;                              // Maximum scale limit

    void Update()
    {
        // 1. Translate the object continuously along the X-axis
        transform.Translate(translationSpeed.x * Time.deltaTime, 0, 0);

        // 2. Rotate the object continuously around the Y-axis
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // 3. Scale the object gradually over time with a limit
        if (transform.localScale.x < maxScale)
        {
            transform.localScale += new Vector3(scaleFactor, scaleFactor, scaleFactor) * Time.deltaTime;
        }
    }
}