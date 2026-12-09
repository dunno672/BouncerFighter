using UnityEngine;

public class PassiveController : MonoBehaviour
{   
    private FighterLogic fighterLogic;
    private Passive runtimePassive;
    void Awake()
    {
        fighterLogic = GetComponent<FighterLogic>();
    }
    void Start()
    {
        if (fighterLogic.fighterInfo.passive != null)
        {
            runtimePassive = Instantiate(fighterLogic.fighterInfo.passive);
            runtimePassive.Initialize(fighterLogic);
        }
    }
    void Update()
    {
        if (runtimePassive != null) runtimePassive.OnTick(Time.deltaTime);
    }
    void OnDestroy()
    {
        if (runtimePassive != null)
        {
            runtimePassive.Dispose();
            Destroy(runtimePassive);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (runtimePassive != null) runtimePassive.OnHitCollision(collision);
    }

}
