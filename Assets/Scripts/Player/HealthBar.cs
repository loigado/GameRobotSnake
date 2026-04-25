using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    public Gradient gradient;

    private float maxHealth;

    public void SetMaxHealth(int health)
    {
        maxHealth = health;
        fillImage.fillAmount = 1f;
        if (gradient != null) fillImage.color = gradient.Evaluate(1f);
    }

    public void SetHealth(int health)
    {
        float fillValue = (float)health / maxHealth;

        fillValue = Mathf.Clamp01(fillValue);

        fillImage.fillAmount = fillValue;
        if (gradient != null) fillImage.color = gradient.Evaluate(fillValue);
    }
}