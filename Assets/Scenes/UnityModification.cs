using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnityModification : MonoBehaviour
{
    public float moveSpeed = 4.0f;
    public float rotationSpeed = 50.0f;
    public float scaleSpeed = 0.5f;
    public float maxScale = 3.0f;

    void Update()
    {
        // 1. Translate the object continuously along one axis (forward).
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        // 2. Rotate the object continuously around one axis (Y-axis).
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // 3. Scale the object gradually over time until it reaches maxScale.
        if (transform.localScale.x < maxScale)
        {
            transform.localScale += new Vector3(scaleSpeed * Time.deltaTime,
                                                scaleSpeed * Time.deltaTime,
                                                scaleSpeed * Time.deltaTime);
        }
    }
}