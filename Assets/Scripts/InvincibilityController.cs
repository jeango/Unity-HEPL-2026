using System.Collections;
using UnityEngine;

public class InvincibilityController : MonoBehaviour
{
    public Color32 invincibleColor = Color.red;
    public Color32 normalColor = Color.white;
    public SpriteRenderer spriteRenderer;
    public Damageable damageable;
    
    private bool _isInvincible = false;
    
    
    IEnumerator InvincibilityFeedback()
    {
        while (_isInvincible)
        {
            spriteRenderer.color = invincibleColor;
            yield return new WaitForSeconds(.2f);
            spriteRenderer.color = normalColor;
            yield return new WaitForSeconds(.2f);
        }
    }

    IEnumerator Invincibility(float duration)
    {
        _isInvincible = true;
        StartCoroutine(InvincibilityFeedback());
        damageable.canTakeDamage = false;
        yield return new WaitForSeconds(duration);
        damageable.canTakeDamage = true;
        _isInvincible = false;
    }
    
    public void TriggerInvincibility(float duration)
    {
        StartCoroutine(Invincibility(duration));
    }
}
