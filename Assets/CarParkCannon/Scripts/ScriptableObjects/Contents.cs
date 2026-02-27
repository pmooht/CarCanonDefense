using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Contents", menuName = "CustomObjects/Contents", order = 1)]
public class Contents : ScriptableObject
{
    public Level[] m_Levels;
}
