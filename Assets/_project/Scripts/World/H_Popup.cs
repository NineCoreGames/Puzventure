using UnityEngine;
using TMPro;

public class H_Popup : MonoBehaviour
{
    [SerializeField] private float riseSpeed = 1.5f;
    [SerializeField] private float lifetime = 1f;

    private TMP_Text text;
    private float age;

    void Awake()
    {
        // Awake, Instantiate anýnda Show() çaðrýlmadan hemen önce çalýþýr
        text = GetComponent<TMP_Text>();
    }

    void Start()
    {
        // Yazýyý kameraya döndür ki her açýdan düz okunsun
        transform.rotation = Camera.main.transform.rotation;
    }

    public void Show(string message)
    {
        text.text = message;
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        text.alpha = 1f - age / lifetime;

        if (age >= lifetime) Destroy(gameObject);
    }
}