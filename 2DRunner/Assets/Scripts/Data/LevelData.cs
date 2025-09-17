using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "LevelSystem/LevelData", order = 0)]
public class LevelData : ScriptableObject
{
    public float[] levelScore;
    public Sprite[] spriteLevel;
    public string[] nameLevelEng;
    public string[] nameLevelRus;
}
