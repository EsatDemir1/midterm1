using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class HeroPlayer : MonoBehaviour
{
    public Animator animController;
    public int heroHealth = 100;
    public TextMeshProUGUI healthText;
    public GameObject hitEffectPrefab;
    public GameObject hitEffect2Prefab;
    public HeroPlayer enemy;
    public GameObject gameOverPanel;
    
    // Update is called once per frame
    public void PlayHitEffect()
    {
        GameObject effect = Instantiate(
            hitEffectPrefab,
            transform.position,
            Quaternion.identity
        );

        ParticleSystem ps = effect.GetComponentInChildren<ParticleSystem>();

        if (ps != null)
        {
            ps.Play();
        }
    }
    public void PlayHitEffect2()
    {
        GameObject effect = Instantiate(
            hitEffect2Prefab,
            transform.position,
            Quaternion.identity
        );

        ParticleSystem ps = effect.GetComponentInChildren<ParticleSystem>();

        if (ps != null)
            ps.Play();
    }

    public void GameOver()
    {
        animController.SetBool("Death", true);
        gameOverPanel.SetActive(true);
    }
    public void GetHurt()
    {
        animController.Play("Hurt");

        PlayHitEffect();



        heroHealth = heroHealth - 20;
       
        healthText.text = "enemy Health: " + heroHealth.ToString();
        
        if (heroHealth <= 0)
        {
            GameOver();
        }
    }
    public void GetHurt2()
    {
        animController.Play("Hurt");
        PlayHitEffect2();
        heroHealth = heroHealth - 25;

        healthText.text = "enemy Health: " + heroHealth.ToString();
        if (heroHealth <= 0)
        {
            GameOver();
        }


    }
    public void GetAttack()
    {
        animController.SetTrigger("Attack");
        
    }
    public void GetAttack2()
    {
        animController.SetTrigger("Attack2");
    }
    public void AttackButton()
    {
        GetAttack();
        enemy.GetHurt();
       


    }
    public void Attack2Button()
    {
        GetAttack2();
        enemy.GetHurt2();

    }
}
