using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private int _value = 0;

    private float _delay = 0.5f;
    private bool _isWork = false;
    private Coroutine _coroutine; 

    public event UnityAction Changed;

    public int Value => _value;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (_isWork)
            {
                StopCoroutine(_coroutine);
                _isWork = false;
            }
            else
            {
                _coroutine = StartCoroutine(CountUp(_delay, _value));
                _isWork = true;
            }
        }
    }

    private IEnumerator CountUp(float delay, int start)
    {
        var wait = new WaitForSeconds(delay);

        while (enabled)
        {
            _value++;
            _text.text = _value.ToString("");

            yield return wait;
        }

        Changed?.Invoke();
    }
}
