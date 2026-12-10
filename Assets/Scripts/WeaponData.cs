using UnityEngine;

public enum WeaponClass { Heavy, Medium, Light }

// Имена должны совпадать с названиями состояний в Animator
public enum AttackAnimation { Attack1, Attack2, Attack3, Attack4 }

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName = "Меч";
    public WeaponClass weaponClass = WeaponClass.Medium;
    public Sprite icon;

    [Header("Анимация")]
    public AttackAnimation attackAnimation = AttackAnimation.Attack1;
    public float hitDelay = 0.1f;         // через сколько секунд после начала анимации наносится урон
    public float attackAnimSpeed = 1f;   // 1 = как нарисовано, 0.5 = в 2 раза медленнее

    [Header("Бой")]
    public int damage = 10;
    public float attackCooldown = 0.5f;   // пауза между ударами
    public float range = 1.2f;            // дальность удара вперёд от AttackPoint
    public float attackHeight = 0.8f;     // высота удара (высота овала)
    public float knockback = 4f;          // сила отбрасывания

    [Header("Ощущения")]
    public float moveSpeedMultiplier = 1f;     // тяжёлое оружие замедляет игрока постоянно
    public float attackSlowDuration = 0.3f;    // сколько длится замедление после удара
    public float attackSlowMultiplier = 0.4f;  // множитель скорости во время удара
}