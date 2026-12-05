using UnityEngine;

public enum WeaponClass { Heavy, Medium, Light }

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName = "Меч";
    public WeaponClass weaponClass = WeaponClass.Medium;

    [Header("Бой")]
    public int damage = 10;
    public float attackCooldown = 0.5f;   // пауза между ударами
    public float range = 1.2f;            // дальность удара
    public float knockback = 4f;          // сила отбрасывания

    [Header("Ощущения")]
    public float moveSpeedMultiplier = 1f; // тяжёлое замедляет игрока
}