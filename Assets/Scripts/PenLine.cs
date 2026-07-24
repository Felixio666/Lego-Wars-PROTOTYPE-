using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PenLine : MonoBehaviour//я створив свій аналог рею
{
    public float ex;//точність вимірювання: якщо потрібна точність 1 до 10 то ex = 0.1
    public float distance;
    public Vector3 Pos;
    public Vector3 dir;
    public readonly List<Vector3> points = new List<Vector3>();
    BoxCollider Collider;
  

    public List<Vector3> Analize(float EX, Vector3 Enter, Vector3 Direction,float Maxdistance)
    {
        Collider = gameObject.AddComponent<BoxCollider>();
        points.Clear();

        
        dir = Direction;
        Pos = Enter;
        Collider.center = Vector3.back * 0.14f + Pos;
        Collider.size = Vector3.one;
        distance = Maxdistance;

        StartCoroutine(StartAnalize(EX));

        return points;
    }
    private IEnumerator StartAnalize(float Ex)
    {
        float dis = 0;
        while (dis<=distance)//боюся що буде заповільно а якщобуде за швидко OnCollisionEnter і -Exit не працюватимуть 
        {
            Collider.center += dir.normalized * Ex;
            dis += (dir.normalized * Ex).magnitude; 
        }

        Debug.Break();
        yield return null;
    }
    // Update is called once per frame
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Evreka");
    }
    private void OnCollisionExit(Collision collision)
    {
        points.Add(Pos);
    }
}
