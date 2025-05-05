using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private Animator anim;

    private bool isOpen = true;

    public void ToggleMenu()
    {
        isOpen = !isOpen;
        anim.SetBool("isOpen", isOpen);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); 
    }

    public void LoadMainHub()
    {
        SceneManager.LoadScene("Main Hub");
    }
}
