using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using DG.Tweening;


public class BirdMoving : MonoBehaviour
{
    private bool isMoving = false;
    public Tilemap tilemap;


    void OnMove(InputValue value)
    {
        if (isMoving == true || value.Get<Vector3>() == new Vector3(0, 0, 0)) return;

        Vector3 input = value.Get<Vector3>();
        Vector3Int offset = Vector3Int.FloorToInt(input);
        Vector3Int cellPos = tilemap.WorldToCell(gameObject.transform.position + offset);

        // 앞의 벽 데이터 가져오기
        tilemap.GetTile(cellPos);

        if (isMoving == false) // 벽판정 추가 필요
        {
            isMoving = true;
            Debug.Log(tilemap.GetCellCenterWorld(cellPos));
            transform.DOMove(tilemap.GetCellCenterWorld(cellPos), 0.08f).SetEase(Ease.InExpo);
            Debug.Log(tilemap.GetCellCenterWorld(cellPos));
            isMoving = false;
        }
        else
        {
            Debug.Log("구구구구구");
            //구구구구구
        }

    }

}
