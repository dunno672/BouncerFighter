using UnityEngine;
using DG.Tweening;
public class PunchVFX : MonoBehaviour
{
    [SerializeField] float punchVFXDuration = 0.2f;
    private Vector3 originalScale;
    void Awake()
    {
        originalScale = transform.localScale;
    }
    public void Play()
    {
       transform.DOKill();
       transform.localScale = originalScale;
       transform.DOPunchScale(new Vector3(0.15f, -0.15f, 0f), punchVFXDuration, 1, 0.4f).SetEase(Ease.InOutElastic);
    }
    void OnDisable()
    {   
       transform.DOKill();
    }
}
