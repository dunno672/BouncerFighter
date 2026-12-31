// using System.Collections;
// using UnityEngine;

// [CreateAssetMenu(fileName = "GhostStepBehaviour", menuName = "FighterSO/Behaviour/GhostStep")]
// public class GhostStepBehaviour : BotBehaviour
// {
//     private Coroutine windupCoroutine;

//     public override void Dispose()
//     {
//         if (windupCoroutine != null && owner != null)
//         {
//             owner.StopCoroutine(windupCoroutine);
//             windupCoroutine = null;
//         }
//         if (isAiming)
//         {
//             if (runtimeSkill != null) runtimeSkill.StopAiming();
//             isAiming = false;
//         }
//     }

//     public override void OnTick(float dt)
//     {
//         if (owner == null || owner.target == null || runtimeSkill == null) return;
//         if (!runtimeSkill.isAvailable || isAiming) return;

//         if (owner.transform.position.y < owner.target.position.y)
//         {
//             Vector2 direction = ((Vector2)(owner.target.position - owner.transform.position)).normalized;
//             owner.aimPoint.right = direction;
//             windupCoroutine = owner.StartCoroutine(GhostStepWindupCoroutine(runtimeSkill));
//         }
//     }

//     private IEnumerator GhostStepWindupCoroutine(Skill skill)
//     {
//         isAiming = true;
//         skill.StartAiming();
//         skill.Aiming();
//         yield return new WaitForSecondsRealtime(windupDuration);
//         skill.StopAiming();
//         isAiming = false;
//         windupCoroutine = null;
//         skill.Execute();
//     }
// }
