using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statsText;

    // Цвет силуэта для ненайденного оружия (подбери под свой фон)
    private static readonly Color LockedColor = new Color(0f, 0f, 0f, 0.7f);

    public void Setup(WeaponData weapon, bool unlocked)
    {
        if (weapon == null) return;

        if (icon != null)
        {
            icon.sprite = weapon.icon;
            icon.enabled = weapon.icon != null;
            icon.color = unlocked ? Color.white : LockedColor;
        }

        if (nameText != null)
            nameText.text = unlocked ? weapon.weaponName : "???";

        if (statsText != null)
        {
            statsText.text = unlocked
                ? ClassName(weapon.weaponClass) + "\nУрон " + weapon.damage +
                  " · " + weapon.attackCooldown.ToString("0.##") + " с"
                : "Не найдено";
        }
    }

    private static string ClassName(WeaponClass weaponClass)
    {
        switch (weaponClass)
        {
            case WeaponClass.Heavy: return "Тяжёлое";
            case WeaponClass.Medium: return "Среднее";
            case WeaponClass.Light: return "Лёгкое";
            default: return "";
        }
    }
}