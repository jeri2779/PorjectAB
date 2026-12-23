using UnityEngine;

public class PlayArea : MonoBehaviour
{
    private const float AspectRatio = 4f / 5f;

    [SerializeField]
    private float areaHeight = 30f;

    private Rect cachedBounds;
    private bool hasBounds;

    public Rect Bounds
    {
        get
        {
            if (!hasBounds)
            {
                CacheBounds();
            }

            return cachedBounds;
        }
    }

    private void CacheBounds()
    {
        float areaWidth = areaHeight * AspectRatio;

        float startX = -areaWidth / 2f;
        float startY = -areaHeight / 2f;

        cachedBounds = new Rect(startX, startY, areaWidth, areaHeight);

        hasBounds = true;
    }

    public Vector2 GetPosition(Vector2 ratio)
    {
        Rect area = Bounds;

        return Rect.NormalizedToPoint(area, ratio);
    }

    private void OnValidate()
    {
        if (cachedBounds.height == areaHeight)
        {
            return;
        }

        hasBounds = false;
    }

    private void OnDrawGizmos()
    {
        Rect area = Bounds;

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(area.center, area.size);
    }
}
