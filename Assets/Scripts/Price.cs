using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Price : MonoBehaviour
{
    private Text price;
    //private int clickCount = 0;
    private int wolfPrice;
    public GameObject newWolf;
    GameObject obj;
    private void Awake()
    {
        
    }
        
    void Start()
    {
        wolfPrice = 10;
        price = GetComponent<Text>();
        obj = GameObject.FindGameObjectWithTag("opera");
    }

    // Update is called once per frame
    private void Update()
    {
        
        price.text = wolfPrice.ToString();
    }

    public void PriceMechanism ()
    {
        if (Wolfguy.carrots >= wolfPrice)
        {
            Wolfguy.carrots -= wolfPrice;//carrots collected minus price

            Instantiate(newWolf, new Vector3(0, 0, 0), Quaternion.Euler(0, 0,0));//additional wolf present
            wolfPrice += 5; //labour cost increase
            GameObject[] wolves = GameObject.FindGameObjectsWithTag("labor"); //looking for wolves in scene
            foreach (GameObject wolf in wolves)
            {
                wolf.GetComponent<Wolfguy>().kiosk = obj;// assign kiosk to the serial field of the newly made wolf 
            }
        }
        else
        {
           //do nothing
        }
    }

}
