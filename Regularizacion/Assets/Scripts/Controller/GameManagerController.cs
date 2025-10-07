using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerController : MonoBehaviour
{
    public static GameManagerController Instance {get; set;}
    void Awake()
    {
        Instance = this;
        
    }

    public void ChangeScene(string name)
    {
        SceneManager.LoadScene(name);
    }

}
