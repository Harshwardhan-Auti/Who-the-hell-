using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

public class GameManager : MonoBehaviour
{
    [Header("Money")]
    [SerializeField] private int totalMoney = 1000;
    public int playerMoney => totalMoney;

    [Header("Player Items ")]
    [SerializeField] private List<CrateResults> playerItems = new List<CrateResults>();
    public IReadOnlyList<CrateResults> itemsWon => playerItems;

    [Header("Panel")]
    [SerializeField] private bool isPanelOpen;
    public bool isToggle => isPanelOpen;

    public static GameManager instance;




    public void Awake()
    {
       

        if (instance != null)
        {

            Destroy(gameObject);
            return;
        }
        else 
        {
            DontDestroyOnLoad(gameObject);
            instance = this ;
        
        
        }
        
    }


    public void CratePurchased(int crateValue)
    {
        
        totalMoney -= crateValue;
    
    
    }

    public void GainedItems(CrateResults result)
    {

        playerItems.Add(result);   
    
    
    }

    public void PanelToggle(bool toggleOn)
    {

        isPanelOpen = toggleOn;

        if (isPanelOpen)
        {
            Time.timeScale = 0f;
            Debug.Log("Time has stopped");
        }
        else
        {
            Time.timeScale = 1f;
            Debug.Log("Time has resumed");

        }



    }
}
