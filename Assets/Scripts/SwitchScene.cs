using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwitchScene : MonoBehaviour

{

    public string sceneName;
    private GameManager gameManagerScript;

    public void Start()
    {
        gameManagerScript = GameManager.instance;
    }

    public void onSwitchingScene()
    {

        gameManagerScript.PanelToggle(false);
        SceneManager.LoadScene(sceneName);
    

    
    }
}
