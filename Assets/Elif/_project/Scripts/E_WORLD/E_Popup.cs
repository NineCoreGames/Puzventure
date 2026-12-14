using UnityEngine;
using TMPro;

public class E_Popup : MonoBehaviour
{
    // ne kadar hızlı yükselir, ne kadar yaşar
    [SerializeField] private float riseSpeed = 1.5f;
    [SerializeField] private float lifetime = 1f;

    private TMP_Text text;
    private float age;  // ortaya çıktığından beri geçen saniye

    void Awake()
    {
        // Awake, Instantiate'in içinde çalışır: Show'dan önce
        text = GetComponent<TMP_Text>();
    }

    void Start()
    {
        // kameraya dön, ona tutulan bir tabela gibi
        transform.rotation = Camera.main.transform.rotation;
    }

    // Altar kopyayı yaptıktan hemen sonra bunu çağırır
    public void Show(string message)
    {
        text.text = message;
    }

    void Update()
    {
        age += Time.deltaTime;
        // yüksel, solukla, sonra kendini sil
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        text.alpha = 1f - age / lifetime;
        if (age >= lifetime) Destroy(gameObject);
    }
}