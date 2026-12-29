// zorluk eğrisinin bir satırı: ne zaman, kaç tane, ne hızla
[System.Serializable]
public class E_Wave
{
    public float startTime = 10f;  // turun kaçıncı saniyesinde
    public int count = 1;          // bu dalgadaki düşman sayısı
    public float speed = 3f;       // yürüme hızı, m/s
}