using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonLogic : MonoBehaviour
{
    public string sceneToLoad;

    public void MyClickHandler()
    {
        Debug.Log("Button wurde gedrückt – wechsle Szene");
        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneManager.LoadScene(sceneToLoad);
    }
}
