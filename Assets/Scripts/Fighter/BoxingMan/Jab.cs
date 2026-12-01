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
        hitzone = jab.transform.Find("Hitzone").gameObject; hitzone.SetActive(false);
        hitbox = jab.transform.Find("Hitbox").gameObject; hitbox.SetActive(false);
        visual = jab.transform.Find("Visual").gameObject;
    }
    public override void Dispose()
    {
        Destroy(jab);
    }
    public override void StartAiming()
    {
        hitzone.SetActive(true);
    }
    public override void Aiming(Vector2 direction)
    {   
        jab.transform.right = direction;
        visual.GetComponent<SpriteRenderer>().flipY = direction.x < 0;
    }
    public override void StopAiming()
    {
        hitzone.SetActive(false);
    }
    public override void Execute(FighterLogic owner, Vector2 direction)
    {
        owner.StartCoroutine(HitboxRoutine(hitbox));
        visual.GetComponent<Animator>().SetTrigger("triggerJabing");
        isAvailable = false;
    }
    IEnumerator HitboxRoutine(GameObject jab)
    {
        jab.SetActive(true);
        yield return new WaitForFixedUpdate();
        jab.SetActive(false);
    }
}
