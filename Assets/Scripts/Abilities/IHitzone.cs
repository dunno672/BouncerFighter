using UnityEngine;

public interface IHitzone
{
    bool IsInzone { get; }
    void SetHitzoneVisual(bool state);
}
