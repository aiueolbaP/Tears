using UnityEngine;
using UnityEngine.UI;

public enum DeathSource { PlayerAttack, Environment }

public class BossHealth : MonoBehaviour
{
    public static BossHealth Instance { get; private set; }

    [SerializeField] private Image BosshealthBarImage;
    private float bossHealth = 200f;
    private float maxBossHealth = 200f;
    private DeathSource lastDamageSource = DeathSource.PlayerAttack;
    private bool wasDefeated = false; 

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void TakeDamage(float amount, DeathSource source)
    {
        if (wasDefeated) return;

        bossHealth -= amount;
        bossHealth = Mathf.Clamp(bossHealth, 0, maxBossHealth);
        lastDamageSource = source;

        Debug.Log($"Boss took {amount} damage by {source}, {bossHealth} left");

        if (BosshealthBarImage != null)
        {
            BosshealthBarImage.fillAmount = bossHealth / maxBossHealth;
        }

   
        if (bossHealth <= 0 && !wasDefeated)
        {
            wasDefeated = true;
            GameManager.Instance.OnBossDefeated(lastDamageSource);
        }
    }

    public bool IsBossDefeated()
    {
        return wasDefeated;
    }
}