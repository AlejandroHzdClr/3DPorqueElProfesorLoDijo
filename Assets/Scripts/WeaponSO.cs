using System;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public float baseDamage = 20f;
    public float attackDistance = 100f;

    private void OnEnable()
    {
        Debug.Log("Hola Mundo!");
    }
}
