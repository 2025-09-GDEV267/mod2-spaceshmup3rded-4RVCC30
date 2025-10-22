using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombGraphics : MonoBehaviour
{
    Vector3 rotationalSpeed = new Vector3 (0f,30f,0f);
    public float sinEquation = 0f;
    public float sinInciment = 1f;
    public float sinSquish = 25f;
    float identitY;
    // Update is called once per frame
    private void Start()
    {
        identitY = transform.position.y;
    }
    void Update()
    {
        if (sinEquation < 630)
        {
            sinEquation += sinInciment;
        }
        else
        {
            sinEquation = 0;
        }

        transform.position = new Vector3(transform.position.x, identitY + ((sinSquish/100) * Mathf.Sin(sinEquation/100)),transform.position.z);

        transform.Rotate(rotationalSpeed * Time.deltaTime);
    }
}
