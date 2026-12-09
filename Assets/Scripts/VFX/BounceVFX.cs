using UnityEngine;
using DG.Tweening;
public class BounceVFX : MonoBehaviour
{
    [SerializeField] float punchVFXDuration = 0.2f;
    private GameObject visual;
    private Vector3 originalScale;
    void Awake()
    {   
        visual = transform.parent.gameObject;
        originalScale = visual.transform.localScale;
    }
    public void Play()
    {
       visual.transform.DOKill();
       visual.transform.localScale = originalScale;
       visual.transform.DOPunchScale(new Vector3(0.15f, -0.15f, 0f), punchVFXDuration, 1, 0.4f).SetEase(Ease.InOutElastic);
    }
    void OnDisable()
    {   
       visual.transform.DOKill();
    }
}
