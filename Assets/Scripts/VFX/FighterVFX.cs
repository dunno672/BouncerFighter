using System.Collections;
using UnityEngine;

public class FighterVFX : MonoBehaviour
{
    [SerializeField] float impactDuration = 0.12f;
    private BounceVFX bounceVFX;
    private FlashVFX flashVFX;
    void Awake()
    {   
        bounceVFX = GetComponent<BounceVFX>();
        flashVFX = GetComponent<FlashVFX>();
    }
    public void PlayBounceVFX()
    {
        bounceVFX.Play();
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
