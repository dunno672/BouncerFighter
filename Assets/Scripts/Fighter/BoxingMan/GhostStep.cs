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
    protected override void OnExecute(FighterLogic owner, Vector2 direction)
    {
        owner.Knockback(direction, force, duration);
        isAvailable = false;
    }
}
