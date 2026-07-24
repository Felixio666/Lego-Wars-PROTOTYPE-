using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    [SerializeField] List<Transform> guns = new List<Transform>();
    [SerializeField] List<Vector2> depressionAngles = new List<Vector2>();
    [SerializeField] Vector2 rotatingAngles;
    [SerializeField] float speed;
    public Vector3 targetPosition;

    private void Update()
    {
        Vector3 newEulerY = transform.localEulerAngles;
        float newAngleY = Mathf.Clamp(targetPosition.y,rotatingAngles.x,rotatingAngles.y);
        newEulerY.y = newAngleY;
        Quaternion newRotationY = Quaternion.Euler(newEulerY);
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, newRotationY, speed * Time.deltaTime);
        for(int i = 0; i < guns.Count; i++)
        {
            Transform t = guns[i];
            Vector3 newEulerX = t.localEulerAngles;
            float newAngleX = Mathf.Clamp(targetPosition.x, depressionAngles[i].y, depressionAngles[i].x);
            newEulerX.x = newAngleX;
            Quaternion newRotationX = Quaternion.Euler(newEulerX);
            t.localRotation = Quaternion.RotateTowards(t.localRotation, newRotationX, speed * Time.deltaTime);

        }
    }
}

