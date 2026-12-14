using UnityEngine;
using TMPro;

namespace Berfin
{
    public class Popup : MonoBehaviour
    {
        [SerializeField] private float riseSpeed = 1.5f;
        [SerializeField] private float lifetime = 1f;

        private TMP_Text text;
        private float age;

        private void Awake()
        {
            text = GetComponent<TMP_Text>();
        }

        private void Start()
        {
            if (Camera.main != null)
            {
                transform.rotation = Camera.main.transform.rotation;
            }
        }

        public void Show(string message)
        {
            if (text != null)
            {
                text.text = message;
            }
        }

        private void Update()
        {
            age += Time.deltaTime;
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;

            if (text != null)
            {
                text.alpha = 1f - (age / lifetime);
            }

            if (age >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}