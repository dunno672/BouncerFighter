using UnityEngine;
[CreateAssetMenu(fileName = "NewGhostStep", menuName = "FighterSO/Skill/GhostStep")]
public class GhostStep : Skill
{
    [SerializeField] private GameObject arrowPrefab;
    private GameObject arrow;
    public override void Initialize(FighterLogic owner)
    {
        arrow = Instantiate(arrowPrefab, owner.transform);
        arrow.SetActive(false);
    }
    public override void Dispose()
    {
        Destroy(arrow);
    }
    public override void StartAiming()
    {
        arrow.SetActive(true);
    }
    public override void Aiming(Vector2 direction)
    {
        arrow.transform.right = direction;
    }
    public override void StopAiming()
    {
        arrow.SetActive(false);
    }
    public override void Execute(FighterLogic owner, Vector2 direction)
    {
        owner.Knockback(direction, force, impulse);
        isAvailable = false;
    }
}
