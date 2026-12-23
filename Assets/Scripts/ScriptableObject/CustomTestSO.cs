using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "New Custom Test SO", menuName = "Scriptable Objects/Custom Test SO")]
public class CustomTestSO : ScriptableObject
{
    public List<CustomSOElement> list = new();
}

[Serializable]
public class CustomSOElement
{
    public LocalizedString stringValue;
}
