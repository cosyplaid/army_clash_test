using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour, IUpdatable
{
    private Transform _transform;
    private Transform _mainCameraTransform;
    public Image _healthBar;

    public Color healthBarColor;

    private void Awake()
    {
        _mainCameraTransform = Camera.main.transform;
        _transform = transform;
        GameLoop.Instance.Register(this);

        _healthBar.color = healthBarColor;
    }

    public void CustomUpdate()
    {
        if (_transform)
            _transform.transform.LookAt(_mainCameraTransform);
    }

    public void UpdateHealthBar(float value)
    {
        _healthBar.fillAmount = value;
    }
}
