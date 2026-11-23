
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenPanel : MonoBehaviour
{

    public GameObject pannel;
    public CrateTester crateTesterScript;
    private GameManager gameManagerScript;

    public void Start()
    {
        gameManagerScript = GameManager.instance;
    }
    public void OnOpeningPanel(InputAction.CallbackContext context )
    {




        if (context.performed  &&  !crateTesterScript.isCrateOpening)
        {

           
            

            if (pannel.activeSelf )
            {
                
                pannel.SetActive(false); 
                gameManagerScript.PanelToggle(false); 


            }
            else if (!gameManagerScript.isToggle)
            {
                pannel.SetActive(true);
             
                gameManagerScript.PanelToggle(true);
                


            }


        }




    }


}
