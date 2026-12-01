using NUnit.Framework;
using UnityEngine;
using System;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private int maxExtraWeapons = 3;
    private class Slot
    {
        //What weapon
        public AutoWeapon prefab;
        //Copy of weapon
        public AutoWeapon instance;
    }

    private readonly List<Slot> slots = new List<Slot>();

    public int Count => slots.Count;
    public int MaxSlots => maxExtraWeapons;
    public bool IsFull => slots.Count >= maxExtraWeapons;

    //UI can redraw the weapon slots
    public event Action OnInventoryChanged;
  
    public bool Has(AutoWeapon weaponPrefab)
    {
        foreach (Slot slot in slots)
            if (slot.prefab == weaponPrefab) return true;

        return false;
    }

    public AutoWeapon GetWeaponAt(int index)
    {
        return (index >= 0 && index < slots.Count) ? slots[index].prefab : null;
    }

    public bool AddWeapon(AutoWeapon weaponPrefab)
    {
        if (weaponPrefab == null) return false;

        if (IsFull) {
            Debug.Log("WeaponInventory: Inventory Full!");
            return false;
        }
        if (Has(weaponPrefab))
        {
            Debug.Log("WeaponInventory: Already have this weapon!");
            return false; //Change to Level weapon
        }

        AutoWeapon instance = Instantiate(weaponPrefab, transform);
        instance.transform.localPosition = Vector3.zero;

        slots.Add(new Slot { prefab = weaponPrefab, instance = instance });
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveWeapon(AutoWeapon weaponPrefab)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].prefab != weaponPrefab) continue;

            Destroy(slots[i].instance.gameObject);
            slots.RemoveAt(i);
            OnInventoryChanged?.Invoke();
            return true;
        }
        return false;
    }
}
