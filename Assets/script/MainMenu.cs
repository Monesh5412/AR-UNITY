using UnityEngine;
using UnityEngine.SceneManagement;


public class Mainmane : MonoBehaviour
{
  public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
}
