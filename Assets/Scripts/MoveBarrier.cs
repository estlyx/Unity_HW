using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBarrier : MonoBehaviour
{
    public float speed = 1f; // Move speed
    public float offset = 4.5f; // Length between endpoints
    public float waitTime = 1f; // Pause time at the endpoints
    private Vector3 pointA;
    private Vector3 pointB;
    private Vector3 currentTarget;
    private bool waiting = false;
    
    // Start is called before the first frame update
    void Start()
    {
        pointA = transform.position;
        pointB = pointA - transform.up * offset;
        currentTarget = pointB;
        // Debug.Log(pointA);
        // Debug.Log(pointB);
    }

    // Update is called once per frame
    void Update()
    {
        if (!waiting)
        {
            // Move from current to target, length at a time must be less than (speed * Time.deltaTime)
            transform.position = Vector3.MoveTowards(transform.position, currentTarget, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, currentTarget) < 0.01f)
            {
                StartCoroutine(WaitAndSwitch());
            }
        }
    }

    System.Collections.IEnumerator WaitAndSwitch()
    {
        waiting = true;
        yield return new WaitForSeconds(waitTime);
        // change target
        currentTarget = (currentTarget == pointA) ? pointB : pointA;
        waiting = false;
    }
}
