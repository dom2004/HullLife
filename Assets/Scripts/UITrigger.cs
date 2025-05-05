using UnityEngine;

public class UITrigger : MonoBehaviour
{
    [SerializeField] private GameObject ui;
    [SerializeField] private GameObject interactionPrompt;

    private bool playerInTrigger = false;
    private bool uiIsOpen = false;

    private void Start()
    {
        if (ui != null)
        {
            ui.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInTrigger = true;
            interactionPrompt.SetActive(true);
            Debug.Log("Player entered UI trigger zone");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInTrigger = false;
            interactionPrompt.SetActive(false);

            if (uiIsOpen)
            {
                CloseMenu();
            }

            Debug.Log("Player exited UI trigger zone");
        }
    }

    private void Update()
    {
        if (playerInTrigger && Input.GetKeyDown(KeyCode.E))
        {
            ToggleMenu();
        }
    }

    private void ToggleMenu()
    {
        uiIsOpen = !uiIsOpen;

        if (ui != null)
        {
            ui.SetActive(uiIsOpen);
        }

        Time.timeScale = uiIsOpen ? 0f : 1f;

        Debug.Log($"Toggled UI: {uiIsOpen}");
    }

    public void CloseMenu()
    {
        uiIsOpen = false;

        if (ui != null)
        {
            ui.SetActive(false);
        }

        Time.timeScale = 1f;
    }
}
