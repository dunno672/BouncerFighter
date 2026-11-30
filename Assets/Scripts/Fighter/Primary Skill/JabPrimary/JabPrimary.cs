using System.Collections;
using UnityEngine;
[CreateAssetMenu(fileName = "NewPrimarySkill", menuName = "FighterSO/PrimarySkill/Jab")]
public class JabPrimary : Skill
{   
    [SerializeField] private GameObject jabPrefab;
    private GameObject jab, hitzone, hitbox, visual;
    public override void Initialize(FighterLogic owner)
    {
        jab = Instantiate(jabPrefab, owner.transform);
        hitzone = jab.transform.Find("Hitzone").gameObject; hitzone.SetActive(false);
        hitbox = jab.transform.Find("Hitbox").gameObject; hitbox.SetActive(false);
        visual = jab.transform.Find("Visual").gameObject; visual.SetActive(false);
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
    }
    public override void StopAiming()
    {
        hitzone.SetActive(false);
    }
    public override void Execute(FighterLogic owner, Vector2 direction)
    {
        owner.StartCoroutine(HitboxRoutine(hitbox));
        owner.StartCoroutine(VisualAnimationRoutine(visual.GetComponent<Animator>()));
    }
    IEnumerator VisualAnimationRoutine(Animator animator)
    {   
        visual.SetActive(true);
        animator.SetTrigger("triggerJabing");
        yield return new WaitForSeconds(0.15f);
        visual.SetActive(false);
    }
    IEnumerator HitboxRoutine(GameObject jab)
    {
        jab.SetActive(true);
        yield return new WaitForFixedUpdate();
        jab.SetActive(false);
    }
}
