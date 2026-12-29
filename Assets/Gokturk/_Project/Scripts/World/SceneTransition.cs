
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Puzventure.Gokturk
{
    public class SceneTransition : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private string sceneToLoad;

        [Header("Door Lock")]
        [SerializeField] private LockedDoor lockedDoor;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            // Check if the door is unlocked
            if (lockedDoor == null || !lockedDoor.IsOpen)
            {
                Debug.Log("The door is locked! Find the key first.");
                return;
            }

            LoadNextScene();
        }

        private void LoadNextScene()
        {
            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                SceneManager.LoadScene(sceneToLoad);
            }
            else
            {
                Debug.LogWarning("Please specify a scene name!");
            }
        }
    }
}
