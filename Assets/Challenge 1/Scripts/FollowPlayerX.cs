using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane; // Drag the Plane object here in the Inspector
    private Vector3 offset = new Vector3(30, 0, 10); // Side-view offset

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    
    // Position the camera relative to the plane
    transform.position = plane.transform.position + offset;
    }
}
