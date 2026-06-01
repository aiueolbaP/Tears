using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Image healthBarImage;
 
    private float currentHealth = 100f;
    private float maxHealth = 100f;
    private string playerPath = "Neutral";
    private string unlockedSkill = "None";

    //Habilidad de escudo

    private float shieldHealth = 0f;
    private float shieldMaxHealth = 30f;
    private bool isDamageBuffActive = false;

    [SerializeField] private Image shieldBarImage;

    void Awake()
    {
        if (Instance == null) Instance = this;
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {

        if (shieldHealth > 0)
        {
            shieldHealth -= amount;
            Debug.Log($"Absorbed {amount} of damage");

            if (shieldHealth < 0)
            {
                shieldHealth = 0;
            }
            UpdateUI();
            return;
        }
            
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateUI();

        if (currentHealth > 0)
        {
            TriggerPlayerHurtAnimation();
        }


        if (currentHealth <= 0)
        {
            EndGame();
        }

    }

    private void TriggerPlayerHurtAnimation()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (player.TryGetComponent(out Animator playerAnim))
            {
                playerAnim.SetTrigger("Hurt");
            }
        }
    }

  //Para el inventario
    public string GetPlayerPath()
    {
        return playerPath;
    }

    public float GetCurrentAttackDamage(float baseDamage)
    {
        if (isDamageBuffActive)
        {
            return baseDamage * 1.3f;
        }
        return baseDamage;
    }

    public void ActivateShield()
    {
        shieldHealth = shieldMaxHealth;
        UpdateUI();
        Debug.Log("Shield activated for 30 health");
    }

    public void SetDamageBuff(bool active)
    {
        isDamageBuffActive = active;
        Debug.Log("Damage buff activated");

    }

    private void UpdateUI()
    {
        if (healthBarImage != null) healthBarImage.fillAmount = currentHealth / maxHealth;
        if (shieldBarImage != null) shieldBarImage.fillAmount = shieldHealth / shieldMaxHealth;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBarImage != null)
        {
            healthBarImage.fillAmount = currentHealth / maxHealth;
        }

    }


    public void EndGame()
    {
        Debug.Log("Game Over");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnBossDefeated(DeathSource source)
    {
  

        if (source == DeathSource.PlayerAttack)
        {
            playerPath = "Human";
            unlockedSkill = "Shield of Purity";
            Debug.Log("<color=cyan>¡Yokai purificado! El ejecutor mantiene su humanidad.</color>");
            
        }
        else if (source == DeathSource.Environment)
        {
            playerPath = "Demon";
            unlockedSkill = "Berserk";
            Debug.Log("<color=purple>¡Yokai consumido por el entorno! El ejecutor se corrompe.</color>");
            
        }

        PlayerSkills skills = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerSkills>();
        if (skills != null)
        {
            skills.UnlockSkill(unlockedSkill);
        }

        
    }

}