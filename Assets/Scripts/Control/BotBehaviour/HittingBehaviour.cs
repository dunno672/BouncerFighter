// using UnityEngine;
// using System.Collections;
// [CreateAssetMenu(fileName = "HitingBehaviour", menuName = "FighterSO/Behaviour/Hitting")]
// public class HittingBehaviour : BotBehaviour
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
//             hitzone?.SetHitzoneVisual(false);
//             runtimeSkill?.StopAiming();
//             isAiming = false;
//         }
//     }

//     public override void OnTick(float dt)
//     {   
//         if (owner == null || owner.target == null || runtimeSkill == null) return;
//         owner.aimPoint.right = (owner.target.position - owner.transform.position).normalized;
//         UsingSkill(runtimeSkill);
//     }   
//     private void UsingSkill(Skill skill)
//     {   
//         if (!skill.isAvailable || isAiming) return;
//         skill.StartAiming();
//         skill.Aiming();
//         if (hitzone != null)
//         {   
//             if (hitzone.IsInzone) {
//                 windupCoroutine = owner.StartCoroutine(HitWindupCoroutine(skill, hitzone));
//             }
//         } 
//     }
    
//     IEnumerator HitWindupCoroutine(Skill skill, IHitzone hitzone)
//     {   
//         hitzone.SetHitzoneVisual(true);
//         skill.Aiming();
//         isAiming = true;
//         yield return new WaitForSecondsRealtime(windupDuration);
//         hitzone.SetHitzoneVisual(false);
//         skill.StopAiming();
//         isAiming = false;
//         windupCoroutine = null;
//         skill.Execute();
//     }
// }
