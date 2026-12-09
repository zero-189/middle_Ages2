using UnityEngine;

// Вешается на каждый фоновый слой. Слой следует за камерой с заданным коэффициентом:
// 1 = приклеен к камере (кажется неподвижным), 0 = двигается вместе с миром.
[DefaultExecutionOrder(300)] // после Cinemachine, чтобы фон не дёргался
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float followX = 0.9f;
    [Range(0f, 1f)]
    [SerializeField] private float followY = 1f;

    [Tooltip("Бесконечное повторение по горизонтали. Нужен SpriteRenderer с Draw Mode = Tiled и шириной минимум в 3 экрана")]
    [SerializeField] private bool infiniteHorizontal = false;

    private Transform cam;
    private Vector3 lastCamPos;
    private float tileWidth;

    private void Start()
    {
        if (Camera.main == null)
        {
            Debug.LogError("ParallaxLayer: не найдена камера с тегом MainCamera!", this);
            enabled = false;
            return;
        }

        cam = Camera.main.transform;
        lastCamPos = cam.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (infiniteHorizontal && sr != null && sr.sprite != null)
            tileWidth = sr.sprite.bounds.size.x * transform.lossyScale.x;
    }

    private void LateUpdate()
    {
        Vector3 delta = cam.position - lastCamPos;
        transform.position += new Vector3(delta.x * followX, delta.y * followY, 0f);
        lastCamPos = cam.position;

        // Сдвигаем слой на целую ширину тайла, когда камера уходит далеко: шов не виден
        if (infiniteHorizontal && tileWidth > 0f)
        {
            float distance = cam.position.x - transform.position.x;
            if (Mathf.Abs(distance) >= tileWidth)
            {
                float offset = distance % tileWidth;
                transform.position = new Vector3(cam.position.x - offset, transform.position.y, transform.position.z);
            }
        }
    }
}