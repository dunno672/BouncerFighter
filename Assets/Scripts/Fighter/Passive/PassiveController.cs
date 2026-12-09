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
        runtimePassive = Instantiate(fighterLogic.fighterInfo.passive);
    }
    void Update()
    {
        runtimePassive.OnTick(fighterLogic, Time.deltaTime);
    }
    void OnDisable()
    {
        Destroy(runtimePassive);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        runtimePassive.OnHitCollision(fighterLogic, collision);
    }

}
