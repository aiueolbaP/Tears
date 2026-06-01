using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSkills : MonoBehaviour
{
    private string activeSkill = "None";
    private bool isSkillOnCooldown = false;

    //Opciones de los skills

    private float buffDuration = 12f;
    private float skillCooldown = 15f;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shieldSFX;
    [SerializeField] private AudioClip berserkSFX;


    [Header("VFX Settings")]
    [SerializeField] private GameObject shieldVFXPrefab; 
    [SerializeField] private GameObject berserkVFXPrefab;


    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void UnlockSkill(string skill)
    {
        activeSkill = skill;
    }

    public void OnTriggerSkill(InputAction.CallbackContext context)
    {

        if (!context.performed) return;

        if (activeSkill == "None" || isSkillOnCooldown) return;
        
        if (activeSkill == "Shield of Purity")
        {
            GameManager.Instance.ActivateShield();
            if (audioSource != null && shieldSFX != null) audioSource.PlayOneShot(shieldSFX);

            if (shieldVFXPrefab != null)
            {
                Instantiate(shieldVFXPrefab, transform.position, Quaternion.identity, transform);
            }

            StartCoroutine(SkillCooldownRoutine());
        }

        else if (activeSkill == "Berserk")
        {
            if (audioSource != null && berserkSFX != null) audioSource.PlayOneShot(berserkSFX);

            if (berserkVFXPrefab != null)
            {
                Instantiate(berserkVFXPrefab, transform.position, Quaternion.identity, transform);
            }
            StartCoroutine(DamageBuffRoutine());
        }
    }


    private IEnumerator DamageBuffRoutine()
    {
        isSkillOnCooldown = true;
        GameManager.Instance.SetDamageBuff(true);

        

        //Que dure el buff lo que debe
        yield return new WaitForSeconds(buffDuration);

        GameManager.Instance.SetDamageBuff(false);


        yield return new WaitForSeconds(skillCooldown);
        isSkillOnCooldown = false;
        Debug.Log("Berserk is ready to use again!");

    }

    private IEnumerator SkillCooldownRoutine()
    {
        isSkillOnCooldown = true;
        yield return new WaitForSeconds(skillCooldown);
        isSkillOnCooldown = false;
        Debug.Log("Shield ready to use again!");
    }


}
