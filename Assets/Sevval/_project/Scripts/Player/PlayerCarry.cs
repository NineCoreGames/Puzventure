
using UnityEngine;
using System.Collections.Generic;

namespace Sevval
{
    public class PlayerCarry : MonoBehaviour
    {
        private PlayerInventory inventory;

        [SerializeField] private Transform carryPoint;
        [SerializeField] private float stackSpacing = 0.35f;
        [SerializeField] private AudioClip pickupSound;

        // Yeni: Taş fırlatma sesi
        [SerializeField] private AudioClip throwSound;

        private List<Cargo> carriedCargos = new List<Cargo>();

        private Rigidbody rb;
        private float baseMass;
        private AudioSource voice;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            inventory = GetComponent<PlayerInventory>();
            voice = GetComponent<AudioSource>();

            if (rb != null)
            {
                baseMass = rb.mass;
            }
        }

        public bool IsCarrying()
        {
            return carriedCargos.Count > 0;
        }

        private void OnTriggerEnter(Collider other)
        {
            Cargo cargo = other.GetComponent<Cargo>();

            if (cargo == null) return;
            if (!cargo.CanBePickedUp()) return;
            if (carriedCargos.Contains(cargo)) return;

            if (voice != null && pickupSound != null)
            {
                voice.PlayOneShot(pickupSound);
            }

            carriedCargos.Add(cargo);

            if (inventory != null && cargo.CountsAsStone())
            {
                inventory.AddStone(1);
            }

            cargo.PickUp(carryPoint);

            UpdateStack();
            UpdateWeight();
        }

        private void UpdateStack()
        {
            for (int i = 0; i < carriedCargos.Count; i++)
            {
                carriedCargos[i].transform.localPosition =
                    Vector3.up * (i * stackSpacing);
            }
        }

        private void UpdateWeight()
        {
            if (rb == null) return;

            float totalWeight = 0f;

            foreach (Cargo cargo in carriedCargos)
            {
                totalWeight += cargo.Weight();
            }

            rb.mass = baseMass + totalWeight;
        }

        // F tuşuyla taşı fırlat
        public void DropCargo()
        {
            if (!IsCarrying()) return;

            int lastIndex = carriedCargos.Count - 1;
            Cargo cargo = carriedCargos[lastIndex];

            carriedCargos.RemoveAt(lastIndex);

            cargo.Drop();

            // Yeni: Fırlatma sesi
            if (voice != null && throwSound != null)
            {
                voice.PlayOneShot(throwSound);
            }

            if (inventory != null && cargo.CountsAsStone())
            {
                inventory.UseStone();
            }

            UpdateStack();
            UpdateWeight();
        }

        public Cargo HandOver()
        {
            if (!IsCarrying()) return null;

            int lastIndex = carriedCargos.Count - 1;
            Cargo cargo = carriedCargos[lastIndex];

            carriedCargos.RemoveAt(lastIndex);

            if (inventory != null && cargo.CountsAsStone())
            {
                inventory.UseStone();
            }

            UpdateStack();
            UpdateWeight();

            return cargo;
        }

        public int GetCargoCount()
        {
            return carriedCargos.Count;
        }
    }
}
