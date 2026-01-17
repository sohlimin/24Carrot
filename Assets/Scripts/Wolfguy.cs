using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wolfguy : MonoBehaviour
{

    public static int WolfCounter = 0;

    public int capacity = 1;

    public GameObject kiosk;
    public float speed;
    public static int carrots = 0;

    int numCarrots = 0;
    private GameObject carrotTarget;

    bool isMoving;

    public int Carrots
    {
        get //read or accessed in ScoreCounter script, line 14, displaying to HUD Carrot Count
        {
            return carrots;
        }
        set //write (added to) when carrot is collected by wolf line line 96, and (minused from) when player hires a wolf in Price script
        {
            carrots = value;

        }
    }
    void Awake()
    {
        WolfCounter += 1;
        Debug.Log("wolfcounter =" + WolfCounter);
    }

    void Update()
    {
        
                if (carrotTarget == null)
                {
                    GameObject[] carrots = GameObject.FindGameObjectsWithTag("Carrot");
                    float closestDistance = float.MaxValue; //MaxValue represents the largest possible value in C#. This field is constant.
                    foreach (GameObject carrot in carrots) //screens all the carrots against themselves to find the closest carrot to the origin/kiosk
                    {
                        float dist = Vector3.Distance(carrot.transform.position, transform.position);
                        if (dist < closestDistance)
                        {
                            carrotTarget = carrot;
                            closestDistance = dist;
                        }
                    }
                    //Debug.Assert(carrotTarget != null);, or we assume there will always be carrots
                }

                GameObject target = numCarrots == capacity ? kiosk : carrotTarget; //if hasCarrot is true, target is assigned kiosk, and if its false, target is assigned carrotTarget 
        if (target != null)
        {
            Vector3 pos = transform.position; //where wolf is located
            Vector3 delta = speed * Time.deltaTime * (target.transform.position - pos).normalized; //vector x speed,adjust for framerate, interpolate or difference
            transform.position = pos + delta; //bringing about wolf motion - HOW TO NOT TRANSLATE IN THE Y AXIS?
            /*
            transform.position = Vector3.MoveTowards
            (transform.position, new Vector3
            (target.transform.position.x,
            transform.position.y,  //fixing the wolf's y-axis - ISSUE, WOLF ANIMATION OVERRIDED - ROOTMOTION??
            target.transform.position.z),
            speed * Time.deltaTime); 
            */
            Vector3 targetPosition = new Vector3(target.transform.position.x,
                                                                         transform.position.y,
                                                                         target.transform.position.z); // only allow turning about the y-axis (no upwards/downwards tilt)
            transform.LookAt(targetPosition); //turning around responsively***newly added  code


            if (Vector3.Distance(pos, target.transform.position) < 1.8)
                {
                            if (numCarrots < capacity)
                            { // just picked up carrot
                
                                numCarrots++;
                
                                Destroy(carrotTarget);
                                carrotTarget = null;
                            }
                            else
                            {
                                Debug.Assert(target == kiosk);
                                // just reached kiosk

                                carrotTarget = null;
                                //carrot just got paid for and is reflected in UI Text
                                carrots += numCarrots;
                                numCarrots = 0;
                    //Debug.Log("carrots = " + carrots);
                }
            }
        }
        
       

    }
}
