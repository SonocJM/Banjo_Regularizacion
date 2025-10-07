using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{

    public void ChangeToSceneLevel(string name)
    {
        SceneManager.LoadScene(name);
    }

}
