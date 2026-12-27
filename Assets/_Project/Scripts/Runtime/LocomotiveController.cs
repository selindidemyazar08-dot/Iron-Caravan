using UnityEngine;

public class LocomotiveController : MonoBehaviour
{
    public float hız = 5f;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.back * hız * Time.deltaTime;  
    }
}
