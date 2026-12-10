using UnityEngine;

// Префаб: SpriteRenderer + Collider2D (Is Trigger) + этот скрипт.
// Подбор по кнопке E: игрок берёт оружие с земли, а своё старое оставляет на его месте.
[RequireComponent(typeof(Collider2D))]
public class WeaponPickup : MonoBehaviour
{
    [SerializeField] private WeaponData weapon;
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private GameObject hint;          // необязательно: подсказка "E", видна рядом с игроком
    [SerializeField] private KeyCode pickupKey = KeyCode.E;
    [SerializeField] private float bobHeight = 0.1f;   // лёгкое покачивание иконки
    [SerializeField] private float bobSpeed = 2f;

    private PlayerAttack playerInRange;
    private Vector3 startPos;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        if (iconRenderer == null)
            iconRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        startPos = transform.position;
        Refresh();
        if (hint != null) hint.SetActive(false);
    }

    // Вызывается генератором уровня
    public void Setup(WeaponData newWeapon)
    {
        weapon = newWeapon;
        Refresh();
    }

    private void Refresh()
    {
        if (iconRenderer != null && weapon != null)
            iconRenderer.sprite = weapon.icon;
    }

    private void Update()
    {
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);

        if (playerInRange != null && Input.GetKeyDown(pickupKey))
            Swap();
    }

    private void Swap()
    {
        WeaponData old = playerInRange.CurrentWeapon;
        playerInRange.SetWeapon(weapon);

        // На земле остаётся прежнее оружие игрока
        weapon = old;
        if (weapon == null)
        {
            Destroy(gameObject);
            return;
        }
        Refresh();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerAttack p = other.GetComponentInParent<PlayerAttack>();
        if (p == null) return;

        playerInRange = p;
        if (hint != null) hint.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerAttack>() != playerInRange) return;

        playerInRange = null;
        if (hint != null) hint.SetActive(false);
    }
}