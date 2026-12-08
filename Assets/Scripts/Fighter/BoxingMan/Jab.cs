using System.Collections;
using UnityEngine;
[CreateAssetMenu(fileName = "NewJabPrimary", menuName = "FighterSO/Skill/Jab")]
public class Jab : Skill
{   
    [SerializeField] private GameObject jabPrefab;
    private GameObject jab, hitzone, hitbox, visual;
    public override void Initialize(FighterLogic owner)
    {
        jab = Instantiate(jabPrefab, owner.transform);
        hitzone = jab.transform.Find("Hitzone").gameObject; hitzone.SetActive(false); hasHitzone = true;
        hitbox = jab.transform.Find("Hitbox").gameObject; hitbox.SetActive(false);
        visual = jab.transform.Find("Visual").gameObject;
    }
    public override void Dispose()
    {
        Destroy(jab);
    }
    protected override void OnStartAiming()
    {
        hitzone.SetActive(true);
    }
    protected override void OnAiming(Vector2 direction)
    {
        jab.transform.right = direction;
        visual.GetComponent<SpriteRenderer>().flipY = direction.x < 0;
    }
    protected override void OnStopAiming()
    {
        if (hitzone != null) hitzone.SetActive(false);
    }
    protected override void OnExecute(FighterLogic owner, Vector2 direction)
    {
        owner.StartCoroutine(HitboxRoutine(hitbox));
        visual?.GetComponent<Animator>().SetTrigger("triggerJabbing");
        isAvailable = false;
    }
    IEnumerator HitboxRoutine(GameObject jab)
    {
        jab.SetActive(true);
        yield return new WaitForFixedUpdate();
        jab.SetActive(false);
    }
}
