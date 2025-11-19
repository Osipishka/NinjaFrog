using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image hpBar;
    [SerializeField] private TextMeshProUGUI itemCount;

    public void UpdateHPBar(float currentHP, float maxHP)
    {
        hpBar.fillAmount = currentHP/maxHP;
    }
    public void UpdateItemCount(int count)
    {
        itemCount.text = count.ToString();
    }

    public void restartButton()
    {
        LoadManager.Instance.Restartlevel();
    }    
}
