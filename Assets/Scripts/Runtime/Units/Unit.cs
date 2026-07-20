using System;
using System.Collections.Generic;
using UnityEngine;
using Managers;

public class Unit : MonoBehaviour, IUnit
{
    [SerializeField] private int team;
    [SerializeField] private List<ArmorStruct> armor;
    [SerializeField] private MeshRenderer selectionSprite;

    private void Awake()
    {
        UnitManager.Instance.availableUnits.Add(this);
        OnDeselected();
    }

    public int GetTeam()
    {
        return team;
    }
    public int GetArmor(float angle)
    {
        foreach(ArmorStruct armorStruct in armor)
        {
            if(angle <= armorStruct.angle)
            {
                return armorStruct.armor;
            }
        }
        return 0;
    }

    public void OnSelected()
    {
        selectionSprite.gameObject.SetActive(true);
    }

    public void OnDeselected()
    {
        selectionSprite.gameObject.SetActive(false);
    }

    public bool IsSelected()
    {
        return selectionSprite.gameObject.activeSelf;
    }
}
