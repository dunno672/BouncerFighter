using UnityEngine;
[CreateAssetMenu(fileName = "NewGhostStep", menuName = "FighterSO/Skill/GhostStep")]
public class GhostStep : Skill
{
    [SerializeField] private GameObject arrowPrefab;
    private GameObject arrow;
    public override void Initialize(FighterLogic owner)
    {
        base.Initialize(owner);
        arrow = Instantiate(arrowPrefab, owner.transform);
        arrow.SetActive(false);
    }
    public override void Dispose()
    {
        if (arrow != null) Destroy(arrow);
    }
    protected override void OnStartAiming()
    {
        arrow.SetActive(true);
    }
    protected override void OnAiming(Vector2 direction)
    {
        arrow.transform.right = direction;
    }
    protected override void OnStopAiming()
    {
        arrow.SetActive(false);
    }
    protected override void OnExecute(Vector2 direction)
    {
        owner.TakeKnockback(new KnockbackData(direction, distance, duration));
    }
}
