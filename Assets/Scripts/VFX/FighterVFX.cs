using System.Collections;
using UnityEngine;

public class FighterVFX : MonoBehaviour
{
    [SerializeField] float impactDuration = 0.12f;
    private PunchVFX punchVFX;
    private FlashVFX flashVFX;
    void Awake()
    {   
        punchVFX = GetComponentInParent<PunchVFX>();
        flashVFX = GetComponentInChildren<FlashVFX>();
    }
    public void PlayPunchVFX()
    {
        punchVFX.Play();
    }
    public void PlayFlashVFX()
    {
        flashVFX.Play(impactDuration);
    }
    public void PlayHitStopVFX()
    {
        StartCoroutine(HitStopRoutine());
    }
    IEnumerator HitStopRoutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(impactDuration);
        Time.timeScale = 1f;
    }
    void OnDisable()
    { 
        Time.timeScale = 1f;
    }

}
