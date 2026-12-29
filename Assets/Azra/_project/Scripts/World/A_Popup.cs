using UnityEngine;
using TMPro;

public class A_Popup : MonoBehaviour
{
    // ne kadar hizli yukselir, ne kadar yasar
    [SerializeField] private float riseSpeed = 1.5f;
    [SerializeField] private float lifetime = 1f;

    private TMP_Text text;
    private float age;   // ortaya ciktigindan beri gecen saniye

    void Awake()
    {
        // Awake, Instantiate'in icinde calisir: Show cagrilmadan once
        text = GetComponent<TMP_Text>();
    }

    void Start()
    {
        // kameraya don: ona dogru tutulan bir tabela gibi
        transform.rotation = Camera.main.transform.rotation;
    }

    // teslim alani kopyayi olusturur olusturmaz bunu cagirir
    public void Show(string message)
    {
        text.text = message;
    }

    void Update()
    {
        age += Time.deltaTime;
        // yuksel, solukla, sonra kendini sil
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        text.alpha = 1f - age / lifetime;
        if (age >= lifetime) Destroy(gameObject);
    }
}