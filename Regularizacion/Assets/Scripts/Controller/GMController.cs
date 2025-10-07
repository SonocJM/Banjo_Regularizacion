using UnityEngine;

public class GMController : MonoBehaviour
{
    public void ChangetoMenu()
    {
        GameManagerController.Instance.ChangeScene("Menu");
    }
}
