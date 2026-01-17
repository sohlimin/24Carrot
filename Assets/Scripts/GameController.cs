using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject carrotPrefab;
    public int carrotSpacing;

 
    void Start()
    {
        
        //create a field of carrots
        for (int x = -90; x <= 90; x += carrotSpacing)
        {
            for (int z = -90; z <= 90; z += carrotSpacing)
            { 
                if(z !=0 && x != 0 && Mathf.Abs(z)!=2 && Mathf.Abs(z) != 1 && Mathf.Abs(x)!=2 && Mathf.Abs(x) != 1 && Mathf.Abs(x) != 3 && Mathf.Abs(z) != 3 && Mathf.Abs(x) != 4 && Mathf.Abs(z) != 4)
                Instantiate(carrotPrefab, new Vector3(x, 1, z), Quaternion.Euler(45, 30, 90));
            }
        }
        
        
        //1
        for (int x = -4; x <= 4; x += carrotSpacing)
        {
            for (int z = -90; z <= -4; z += carrotSpacing)
            {
                Instantiate(carrotPrefab, new Vector3(x, 1, z), Quaternion.Euler(45, 30, 90));
            }
        }
        //2
        for (int x = 4; x <= 90; x += carrotSpacing)
        {
            for (int z = -4; z <= 4; z += carrotSpacing)
            {
                Instantiate(carrotPrefab, new Vector3(x, 1, z), Quaternion.Euler(45, 30, 90));
            }
        }
        //3
        for (int x = -4; x <= 4; x += carrotSpacing)
        {
            for (int z = 4; z <= 90; z += carrotSpacing)
            {
                Instantiate(carrotPrefab, new Vector3(x, 1, z), Quaternion.Euler(45, 30, 90));
            }
        }
        //4
        for (int x = -90; x <= -4; x += carrotSpacing)
        {
            for (int z = -4; z <= 4; z += carrotSpacing)
            {
                Instantiate(carrotPrefab, new Vector3(x, 1, z), Quaternion.Euler(45, 30, 90));
            }
        }
        

    }
}
