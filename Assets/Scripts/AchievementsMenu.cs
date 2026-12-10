using TMPro;
using UnityEngine;

public class AchievementsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform container;
    [SerializeField] private WeaponSlotUI slotPrefab;
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private WeaponData[] allWeapons;

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void Open()
    {
        if (panel == null || container == null || slotPrefab == null)
        {
            Debug.LogError("AchievementsMenu: не назначены Panel, Container или Slot Prefab!", this);
            return;
        }

        panel.SetActive(true);
        Rebuild();
    }

    public void Close()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    // Для кнопки «Сбросить коллекцию»
    public void ResetCollection()
    {
        WeaponCollection.Reset();

        if (panel != null && panel.activeSelf)
            Rebuild();
    }

    private void Rebuild()
    {
        // Убираем старые карточки сразу, чтобы они не мешали сетке
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            GameObject old = container.GetChild(i).gameObject;
            old.SetActive(false);
            Destroy(old);
        }

        int total = 0;
        int found = 0;

        if (allWeapons != null)
        {
            foreach (WeaponData weapon in allWeapons)
            {
                if (weapon == null) continue;

                bool unlocked = WeaponCollection.IsUnlocked(weapon);
                WeaponSlotUI slot = Instantiate(slotPrefab, container);
                slot.Setup(weapon, unlocked);

                total++;
                if (unlocked) found++;
            }
        }

        if (counterText != null)
            counterText.text = total > 0 ? "Collected: " + found + " / " + total : "No weapon";
    }
}