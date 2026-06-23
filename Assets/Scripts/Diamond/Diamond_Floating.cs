using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Diamond_Floating : MonoBehaviour
{
    public float rotateSpeed = 22.5f;

    void Update()
    {
        transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.CollectDiamond();
            Destroy(gameObject);
        }
    }
}
