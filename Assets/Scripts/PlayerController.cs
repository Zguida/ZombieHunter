using System;
using StarterAssets;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private HealthUI _healthUI;
    private double _health = 100;
    public GameObject GameOverUI;
    private bool isPaused = false;
    public StarterAssetsInputs inputs;
    

    void Start()
    {
        _healthUI = GetComponentInParent<HealthUI>();
    }
    

    public void TakeDamage(float damage)
    {
        _health = Math.Round(_health - damage);
        _healthUI.ModifyHealth(_health);
        if (_health <= 0)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        GameOverUI.SetActive(true);
        inputs.cursorInputForLook = false;
        inputs.cursorLocked = true;
        inputs.LookInput(Vector2.zero);
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
