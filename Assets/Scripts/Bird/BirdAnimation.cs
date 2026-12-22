using UnityEngine;

public class BirdAnimation : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    public Sprite[] side;
    public Sprite[] up;
    public Sprite[] down;

    private Vector3Int lastOffset;
    private int walkIndex; // 0 ~ 3
    private bool isFly;
    private bool isHit;
    private float cooltime;

    private void SetSprite(int index)
    {
        if (lastOffset == new Vector3Int(1, 0, 0))
        {
            spriteRenderer.sprite = side[index];
        }
        else if (lastOffset == new Vector3Int(-1, 0, 0))
        {
            spriteRenderer.flipX = true;
            spriteRenderer.sprite = side[index];
        }
        else if (lastOffset == new Vector3Int(0, 1, 0))
        {
            spriteRenderer.sprite = up[index];
        }
        else if (lastOffset == new Vector3Int(0, -1, 0))
        {
            spriteRenderer.sprite = down[index];
        }
    }

    public void Update()
    {
        if (isHit)
        {
            SetSprite(4);

            if (cooltime <= 0.1f)
            {
                SetSprite(5);
            }
            if (cooltime <= 0f)
            {
                isHit = false;
            }
        }
        if (isFly) {
            if (cooltime >= 0.05f)
            {
                SetSprite(6);
            }
            else
            {
                SetSprite(7);
            }
            if (cooltime <= 0f)
            {
                cooltime = 0.1f;
            }
        }
        cooltime -= Time.deltaTime;
    }

    public void Move(Vector3Int offset)
    {
        lastOffset = offset;
        spriteRenderer.flipX = false;
        SetSprite(walkIndex);
        walkIndex = (walkIndex + 1) % 4;
    }

    public void SetFly(bool fly)
    {
        isFly = fly;
        if (!fly)
        {
            SetSprite(walkIndex);
        }
    }

    public void SetHit()
    {
        isHit = true;
        cooltime = 0.1f;
    }
}
