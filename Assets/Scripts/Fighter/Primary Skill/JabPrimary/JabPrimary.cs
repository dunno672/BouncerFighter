using System.Collections;
using UnityEngine;
[CreateAssetMenu(fileName = "NewPrimarySkill", menuName = "FighterSO/PrimarySkill/Jab")]
public class JabPrimary : Skill
{   
    [SerializeField] private GameObject jabAimPrefab;
    [SerializeField] private GameObject jabExecutePrefab;
    [SerializeField] private float force;
    private GameObject jabAim;
    private GameObject jabExecute;
    public override void Initialize(FighterLogic owner)
    {
        jabAim = Instantiate(jabAimPrefab, owner.transform);
        jabExecute = Instantiate(jabExecutePrefab, owner.transform);
        jabExecute.GetComponent<IAttack>().SetForce(force);
        jabAim.SetActive(false);
        jabExecute.SetActive(false);
    }
    public override void Dispose()
    {
        Destroy(jabAim);
        Destroy(jabExecute);
    }
    public override void StartAiming()
    {
        jabAim.SetActive(true);
    }
    public override void Aiming(FighterLogic owner, Vector2 direction)
    {   
        jabAim.transform.right = direction;
    }
    public override void StopAiming()
    {
        jabAim.SetActive(false);
    }
    public override void Execute(FighterLogic owner, Vector2 direction)
    {
        jabExecute.transform.right = direction;
        owner.StartCoroutine(ExecuteRoutine(jabExecute));
    }
    IEnumerator ExecuteRoutine(GameObject jab)
    {
        jab.SetActive(true);
        yield return new WaitForEndOfFrame();
        jab.SetActive(false);
    }
}
