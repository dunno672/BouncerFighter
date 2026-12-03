using UnityEngine;

public class PassiveController : MonoBehaviour
{   
    private FighterLogic fighterLogic;
    private Passive runtimePassive;
    public void SetFighterLogic(FighterLogic fighterLogic) => this.fighterLogic = fighterLogic;
    public void SetPassive(Passive passive) => runtimePassive = Instantiate(passive);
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
