using System.Collections;
using System;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private int _value = 0;
    [SerializeField] private InputReader _inputReader;

    public event Action Changed;

    private Coroutine _coroutine;

    private float _delay = 0.5f;
    private bool _isWork = false;

    public int Value => _value;

    private void OnEnable()
    {
        _inputReader.Clicked += Work;
    }

    private void OnDisable()
    {
        _inputReader.Clicked -= Work;
    }

    private void Work()
    {
        if (_isWork)
        {
            _isWork = false;
            StopCoroutine(_coroutine);
        }
        else
        {
            _isWork = true;
            _coroutine = StartCoroutine(CountUp(_delay));
        }
    }

    public void Stop()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private IEnumerator CountUp(float delay)
    {
        var wait = new WaitForSeconds(delay);

        while (enabled)
        {
            _value++;
            Changed?.Invoke();

            yield return wait;
        }

    }
}
