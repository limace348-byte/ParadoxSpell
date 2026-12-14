using UnityEngine;

public class SceneTrigger : MonoBehaviour
{
    [Header("Scene Trigger Settings")]
    [SerializeField] private string sceneName;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            // Load the specified scene when the player enters the trigger
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
