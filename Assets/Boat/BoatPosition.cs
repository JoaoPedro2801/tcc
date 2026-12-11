using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoatPosition : MonoBehaviour
{
    private GameObject boat;
    private 

    void Start()
    {
        boat = gameObject;
    }

    void Update()
    {
        if (boat.transform.position.x > 5000 || boat.transform.position.x < -3000 || boat.transform.position.z > 4000 || boat.transform.position.z < -4000)
        {
            if (boat.transform.position.x < 0 && boat.transform.position.z < 0)
            {
                boat.transform.position = new Vector3(-2000, 49f, -3000);
            }
            else if (boat.transform.position.x > 0 && boat.transform.position.z > 0)
            {
                boat.transform.position = new Vector3(4000, 49f, 3000);
            }
            else if (boat.transform.position.x < 0 && boat.transform.position.z > 0)
            {
                boat.transform.position = new Vector3(-2000, 49f, 3000);
            }
            else
            {
                boat.transform.position = new Vector3(4000, 49f, -3000);
            }
        }
    }
}