using UnityEngine;

[CreateAssetMenu(fileName = "NewFighter", menuName = "FighterSO/Info")]
public class FighterInfo : ScriptableObject
{
    public string fighterName;
    public Sprite fighterSprite;
    public int maxHealth;
    public float baseSpeed;
    public PassiveInfo passiveInfo;
    public SkillInfo[] skillInfo;
}
