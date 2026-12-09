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
    public float range = 1.2f;            // длина удара (ширина овала)
    public float attackHeight = 0.8f;     // высота удара (высота овала)
    public float knockback = 4f;          // сила отбрасывания

    [Header("Ощущения")]
    public float moveSpeedMultiplier = 1f;     // тяжёлое оружие замедляет игрока постоянно
    public float attackSlowDuration = 0.3f;    // сколько длится замедление после удара
    public float attackSlowMultiplier = 0.4f;  // множитель скорости во время удара
}