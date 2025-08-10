using UnityEngine;
using UnityEngine.SceneManagement;


public class BackHome : MonoBehaviour
{

      public void GoToPlay()
    {
        SceneManager.LoadSceneAsync(1);
 }
    public void GoToHome()
    {
        SceneManager.LoadSceneAsync(0);
 }
}
