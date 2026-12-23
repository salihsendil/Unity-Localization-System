using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "New Custom Test SO", menuName = "Scriptable Objects/Custom Test SO")]
public class CustomTestSO : ScriptableObject
{
    public List<CustomSOElement> list = new();

    //private void OnValidate()
    //{
    //    for (int i = 0; i < list.Count; i++)
    //    {
    //        if (list[i] != null)
    //            list[i].localizationKey = $"list_element_{i}";
    //    }
    //}
}

[Serializable]
public class CustomSOElement
{
    public LocalizedString stringValue;
}
