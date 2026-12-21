using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using DG.Tweening;


public class BirdMoving : MonoBehaviour
{
    private bool isMoving = false;
    public Tilemap groundTilemap;
    public Tilemap WallTilemap;


    void OnMove(InputValue value)
    {
        if (isMoving == true || value.Get<Vector3>() == new Vector3(0, 0, 0)) return;

        // 이동 위치 계산
        Vector3 input = value.Get<Vector3>();
        Vector3Int offset = Vector3Int.FloorToInt(input);
        Vector3Int cellPos = groundTilemap.WorldToCell(gameObject.transform.position + offset);

        // 이동 위치 벽 데이터 가져오기
        bool isWall = WallTilemap.HasTile(cellPos);

        if (isMoving == false && isWall == false)
        {
            isMoving = true;
            Debug.Log(groundTilemap.GetCellCenterWorld(cellPos));
            transform.DOMove(groundTilemap.GetCellCenterWorld(cellPos), 0.08f).SetEase(Ease.InExpo);
            Debug.Log(groundTilemap.GetCellCenterWorld(cellPos));
            isMoving = false;
        }
        else
        {
            Debug.Log("구구구구구");
            //구구구구구
        }

    }

}
