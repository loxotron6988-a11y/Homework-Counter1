using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _counterView;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.Changed += DisplayCounter;
    }

    private void OnDisable()
    {
        _counter.Changed -= DisplayCounter;
    }

    public void DisplayCounter()
    {
        int value = _counter.Value;
        _counterView.text = value.ToString("");
    }
}
