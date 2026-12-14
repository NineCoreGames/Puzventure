using System.Collections.Generic;
using UnityEngine;

public class A_PlayerCarry : MonoBehaviour
{
    // Inspector'da atanacak: oyuncunun kafasindaki tasima noktasi
    [SerializeField] private Transform carryPoint;
    [SerializeField] private int maxCarry = 3;          // ayni anda en fazla kac tas
    [SerializeField] private float stackHeight = 1f;    // ust uste taslar arasi mesafe
    [SerializeField] private AudioClip pickupSound;     // YENI (W10): tasi alinca kisa blip

    private List<A_Cargo> carried = new List<A_Cargo>();   // son eleman = en ustteki
    private Rigidbody rb;        // oyuncunun govdesi
    private float baseMass;      // eli bosken kutlesi
    private AudioSource voice;   // YENI (W10): oyuncunun hoparloru

    void Start()
    {
        // govdeyi bir kere bul, bos eldeki kutleyi hatirla
        rb = GetComponent<Rigidbody>();
        baseMass = rb.mass;
        voice = GetComponent<AudioSource>();   // YENI (W10): ayni objedeki Audio Source
    }

    // Baska script'ler "elinde bir sey var mi?" diye soracak
    public bool IsCarrying()
    {
        return carried.Count > 0;
    }

    // Kac tas tasiyoruz?
    public int CarryCount()
    {
        return carried.Count;
    }

    void OnTriggerEnter(Collider other)
    {
        // Who? - dokundugum sey tas mi?
        A_Cargo cargo = other.GetComponent<A_Cargo>();
        if (cargo == null) return;                  // tas degil
        if (carried.Count >= maxCarry) return;      // kafa dolu
        if (!cargo.CanBePickedUp()) return;         // yeni dustu

        // Act - al, kafadaki yiginin en ustune koy
        cargo.PickUp(carryPoint);
        cargo.transform.localPosition = Vector3.up * stackHeight * carried.Count;
        carried.Add(cargo);
        UpdateMass();
        voice.PlayOneShot(pickupSound);   // YENI (W10): kisa bir blip
    }

    // Tehlikeler ve E tusu: en ustteki tas duser
    public void DropCargo()
    {
        if (!IsCarrying()) return;
        int top = carried.Count - 1;
        A_Cargo cargo = carried[top];
        carried.RemoveAt(top);
        cargo.Drop();
        UpdateMass();
    }

    // Teslimat alani: en ustteki tasi verir
    public A_Cargo HandOver()
    {
        if (!IsCarrying()) return null;
        int top = carried.Count - 1;
        A_Cargo cargo = carried[top];
        carried.RemoveAt(top);
        UpdateMass();
        return cargo;
    }

    // kutle = bos kutle + kafadaki taslarin agirliklari
    void UpdateMass()
    {
        float extra = 0f;
        foreach (A_Cargo c in carried) extra += c.Weight();
        rb.mass = baseMass + extra;
    }
}