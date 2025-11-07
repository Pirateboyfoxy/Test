using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagment : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoToSceneOne()
    {
        SceneManager.LoadScene("SceneOne");
    }    

    public void GoToSceneTwo()
    {
        SceneManager.LoadScene("SceneTwo");
    }  

    public void SampleScene()
    {
        SceneManager.LoadScene("SampleScene");
    }  
}
