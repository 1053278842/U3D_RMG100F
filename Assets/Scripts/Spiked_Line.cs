using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spiked_Line : MonoBehaviour
{
    LineRenderer lr;
    public Transform startPoint;
    public Transform endPoint;
    void Start()
    {
        lr = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        lr.SetPosition(0,startPoint.position);
        lr.SetPosition(1, endPoint.position);
    }
}
