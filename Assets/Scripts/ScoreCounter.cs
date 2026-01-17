using UnityEngine;
using System.Collections;
using UnityEngine.UI;  // IMPORTANT!!!!!!!!

public class ScoreCounter : MonoBehaviour
{

    [SerializeField] public Text scoreText;  // public if you want to drag your text object in there manually
 
    public void Update()
    {
        scoreText.text = Wolfguy.carrots.ToString();  // make it a string to output to the Text object
    }
}



/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarrotHUD : MonoBehaviour
{
    [SerializeField] Text carrotText;

    public static int carrots = 0;

    private void Awake()
    {
        UpdateHUD();
    }

    /*Csharp properties
    public int Carrots
    {
        get
        {
            return carrots;
        }
        set
        {
            carrots = value;
            UpdateHUD();
        }
    }
    public void UpdateHUD()
    {
        carrotText.text = carrots.ToString();
    }
    
}*/

