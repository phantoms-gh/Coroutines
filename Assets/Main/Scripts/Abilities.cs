using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Abilities : MonoBehaviour
{
    public Button[] abilityButtons;
    public float[] cooldowns = { 2f, 4f, 6f };

    public Renderer targetRenderer;
    private Color[] colors = { Color.red, Color.green, Color.blue };

    void Start()
    {
        targetRenderer.material.color = Color.black;
        if (abilityButtons != null)
        {
            for (int i = 0; i < abilityButtons.Length; i++)
            {
                if (abilityButtons[i] != null)
                    abilityButtons[i].interactable = true;
            }
        }
    }

    public void UseAbility1() => UseAbility(0);
    public void UseAbility2() => UseAbility(1);
    public void UseAbility3() => UseAbility(2);

    public void UseAbility(int index)
    {
        if (index < 0 || index >= abilityButtons.Length) return;
        if (!abilityButtons[index].interactable) return;

        if (targetRenderer != null)
            targetRenderer.material.color = colors[index % colors.Length];

        StartCoroutine(CooldownRoutine(index));
    }

    IEnumerator CooldownRoutine(int index)
    {
        Button btn = abilityButtons[index];
        btn.interactable = false;

        yield return new WaitForSeconds(cooldowns[index]);

        btn.interactable = true;
    }
}