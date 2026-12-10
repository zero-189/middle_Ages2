using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Повесь на Canvas (или на объект-контейнер HUD оружия в углу экрана)
public class WeaponHUD : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText; // необязательно
    [SerializeField] private PlayerAttack player; // если пусто — найдётся автоматически

    private void Start()
    {
        if (player == null)
            player = FindFirstObjectByType<PlayerAttack>();

        if (player == null)
        {
            Debug.LogError("WeaponHUD: игрок с PlayerAttack не найден!", this);
            return;
        }

        player.OnWeaponChanged += Show;
        Show(player.CurrentWeapon);
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnWeaponChanged -= Show;
    }

    private void Show(WeaponData weapon)
    {
        bool hasWeapon = weapon != null;

        if (icon != null)
        {
            icon.sprite = hasWeapon ? weapon.icon : null;
            icon.enabled = hasWeapon && weapon.icon != null;
        }

        if (nameText != null)
            nameText.text = hasWeapon ? weapon.weaponName : "";
    }
}