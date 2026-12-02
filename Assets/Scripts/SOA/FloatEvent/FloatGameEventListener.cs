using System;
using UnityEngine.Events;

[Serializable]
public class FloatUnityEvent : UnityEvent<float> { }
public class FloatGameEventListener : GameEventListener<float, FloatGameEvent, FloatUnityEvent> { }
