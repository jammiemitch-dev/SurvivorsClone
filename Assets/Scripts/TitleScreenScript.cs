using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnButtonPress(GameObject button)
    {
        if(button.name == "StartButton")
        {
            SceneManager.LoadScene("SampleScene");
        }

        if(button.name == "QuitButton")
        {
            Application.Quit();
        }

        if(button.name == "TitleButton")
        {
            SceneManager.LoadScene("TitleScreen");
        }

    }

}
