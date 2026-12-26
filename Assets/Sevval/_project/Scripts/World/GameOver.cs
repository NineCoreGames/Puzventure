using Puzventure.Gokturk;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sevval
{
    public class GameOver : MonoBehaviour
    {
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private PlayerLook playerLook;

        public void Show()
        {
            resultText.text = "GAME OVER";

            if (playerLook != null)
            {
                playerLook.DisableLook();
            }
            else
            {
                Debug.LogWarning("PlayerLook referansı atanmamış!");
            }

            gameObject.SetActive(true);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}