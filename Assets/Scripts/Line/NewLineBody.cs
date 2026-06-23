using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewLineBody : MonoBehaviour
{
    public GameObject Body;

    void FixedUpdate()
    {
        Body.transform.position = transform.position;
        if (Physics.Raycast(Body.transform.position, Vector3.down, 0.58f))
        {
            Instantiate(Body);
        }
    }
}
