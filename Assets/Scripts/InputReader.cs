using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    [SerializeField] private int _mouseButtonIndex;

    public event Action Clicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(_mouseButtonIndex))
        {
            Clicked?.Invoke();
        }
    }
}
