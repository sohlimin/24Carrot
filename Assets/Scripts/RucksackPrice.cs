using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class RucksackPrice : MonoBehaviour
{
    private Text price;
    private int rucksackPrice;
    public GameObject newBag;
    public GameObject holder;
    
    void Start()
    {
        holder.SetActive(false);
        rucksackPrice = 25;
        price = GetComponentInChildren<Text>();

    }

    void Update()
    {
        if(Wolfguy.WolfCounter > 1)
        {
            holder.SetActive(true);
            price.text = rucksackPrice.ToString();

        }
        
    }
    public void RucksackPriceMechanism()
    {
        if (Wolfguy.carrots >= rucksackPrice)
        {
            Wolfguy.carrots -= rucksackPrice;//carrots collected minus price
            GameObject[] wolves = GameObject.FindGameObjectsWithTag("labor"); 
            foreach (GameObject wolfGO in wolves)
            {
                Wolfguy wolf = wolfGO.GetComponent<Wolfguy>();
                if (wolf.capacity == 1)
                {
                    wolf.capacity = 5;
                    //GameObject bag = Instantiate(newBag, new Vector3(1,3,-3), Quaternion.identity);//additional bag
                    GameObject bag = Instantiate(newBag, new Vector3(wolf.transform.position.x, wolf.transform.position.y, wolf.transform.position.z), Quaternion.identity);//additional bag

                    bag.transform.SetParent(wolf.transform);//edge case 2 bags on same wolf, or all the  wolves already has a bag
                                                            //bag.transform.localPosition = Vector3.zero;
                    Debug.Log(bag.gameObject.name + " spawned.");
                    break;
                }

            }
            rucksackPrice += 5;

        }
    }
}
