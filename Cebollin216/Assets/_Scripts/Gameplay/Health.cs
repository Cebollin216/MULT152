using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    [Header("Health Bar")]
    public Slider healthSlider;
    public Image healthFill;

    [Header("Health Text")]
    public TMP_Text healthText;

    [Header("Health Setting")]
    public int maxHealth = 100;
    public int currentHealth;
    public event System.Action<int> OnHealthChanged;

    [Header("Damage")]
    [SerializeField] private PlayerDamageEffects damageEffects;

    [Header("Game Over")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isDead;

    void Start()
    {
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        isDead = currentHealth == 0;
        OnHealthChanged?.Invoke(currentHealth);

        if (damageEffects != null)
            damageEffects.ShowDamageFlash();

        UpdateHealthUI();

        if (isDead)
            StartCoroutine(GameOver());
    }

    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        healthSlider.value = currentHealth;
        healthText.text = "HP " + currentHealth + " / " + maxHealth;
        healthFill.color = Color.Lerp(
            Color.red, Color.green, currentHealth / (float)maxHealth
        );
    }

    private IEnumerator GameOver()
    {
        healthText.text = "GAME OVER";
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(2f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}