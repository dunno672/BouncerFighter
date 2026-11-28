using UnityEngine;

[CreateAssetMenu(fileName = "NewFighter", menuName = "FighterSO/Info")]
public class FighterInfo : ScriptableObject
{
    public string fighterName;
    public int maxHealth;
    public Passive passive;
}
