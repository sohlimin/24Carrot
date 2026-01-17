using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
     void Update()
    {
       // if (Input.GetMouseButtonDown(0))
        //    LoadNextScene();
     }
    public void LoadNextScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        int nextLevelBuildIndex = 1 - scene.buildIndex;
        SceneManager.LoadScene(nextLevelBuildIndex);
    }
    public void LoadStartScene(int level)
    {
        SceneManager.LoadScene(0);
    }
}
