using SpirEngine.Components;
using SpirEngine.Interfaces;

namespace SpirEngine;

public class Camera : Component, IOnCreate
{
    public static Camera? MainCamera { get; private set; }
    public bool IsMain { get; private set; }

    public void SetMain()
    {
        MainCamera = this;
        IsMain = true;
    }

    public void OnCreate()
    {
        if (MainCamera == null) SetMain();
    }

    public float FieldOfView { get; set; } = 90f;
}
