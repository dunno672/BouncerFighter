using UnityEngine;

public class FighterController : MonoBehaviour
{
    private FighterMover fighterMover;
    void Awake()
    {
        fighterMover = GetComponent<FighterMover>();
    }
}
