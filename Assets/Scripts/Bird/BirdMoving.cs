using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using DG.Tweening;
using System;
using UnityEngine.Rendering;
using System.Linq;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using Unity.Collections;
using System.Collections.Generic;


public class BirdMoving : MonoBehaviour
{
    private bool isMoving = false;

    public Tilemap groundTilemap;
    public Tilemap WallTilemap;
    public Tilemap SkyTilemap;

    public List<Tile> doorTiles;
    public List<Tile> wallTiles;

    public GameObject camera;

    public BirdStateScript birdState;
    private CameraMove cameraState;

    void Start()
    {
        birdState = GetComponent<BirdStateScript>();
        cameraState = camera.GetComponent<CameraMove>();
    }

    void OnMove(InputValue value)
    {
        if (isMoving == true) return;

        // 이동 셀 위치 계산
        Vector3 input = value.Get<Vector3>();
        Vector3Int offset = Vector3Int.FloorToInt(input);
        Vector3Int cellPos = groundTilemap.WorldToCell(gameObject.transform.position + offset);

        // 이동 위치 벽 데이터 가져오기
        bool isWall = WallTilemap.HasTile(cellPos);
        if (isWall == true) birdState.moveDirHistory.Clear();

        // 벽 없을 시 이동
        if (isWall != true)
        {
            if (offset == new Vector3Int(1, 0, 0))
            {
                isMoving = true;
                birdState.AppendMoveDir(BirdStateScript.moveDirection.Right);
            }
            else if (offset == new Vector3Int(-1, 0, 0))
            {
                isMoving = true;
                birdState.AppendMoveDir(BirdStateScript.moveDirection.Left);
            }
            else if (offset == new Vector3Int(0, 1, 0))
            {
                isMoving = true;
                birdState.AppendMoveDir(BirdStateScript.moveDirection.Up);
            }
            else if (offset == new Vector3Int(0, -1, 0))
            {
                isMoving = true;
                birdState.AppendMoveDir(BirdStateScript.moveDirection.Down);
            }
            else
            {
                return;
            }
            cameraState.updateCameraState(offset);

            // 일반 이동
            // Debug.Log(groundTilemap.GetCellCenterWorld(cellPos));
            transform.DOMove(groundTilemap.GetCellCenterWorld(cellPos), 0.08f).SetEase(Ease.InExpo)
                .OnComplete(() => { chekeFly(cellPos, offset); });
            // Debug.Log(groundTilemap.GetCellCenterWorld(cellPos));

        }

        // 특수 벽일 시 특수 패턴(부수기) / 0~3까지(부서지기)
        if (wallTiles.Contains(WallTilemap.GetTile(cellPos)))
        {
            int tileIndex = wallTiles.IndexOf((Tile)WallTilemap.GetTile(cellPos));
            if (tileIndex + 1 <= 2)
            {
                WallTilemap.SetTile(cellPos, wallTiles[tileIndex + 1]);
            }
            else
            {
                WallTilemap.SetTile(cellPos, null);
            }

        }
        else if (doorTiles.Contains(WallTilemap.GetTile(cellPos)))
        {
            int tileIndex = doorTiles.IndexOf((Tile)WallTilemap.GetTile(cellPos));
            if (tileIndex + 1 <= 2)
            {
                WallTilemap.SetTile(cellPos, doorTiles[tileIndex + 1]);
            }
            else
            {
                WallTilemap.SetTile(cellPos, null);
            }

        }
    }


    void chekeFly(Vector3Int nowCellPos, Vector3Int offset)
    {
        Debug.Log("chekeFly 호출 됨");

        int lastIndex = birdState.moveDirHistory.Count - 1;
        Vector3Int nextCellPos = nowCellPos + offset;
        int cnt = 0;

        // 앞칸 하늘 + 날기 커멘드 => 난다~(벽까지)
        if (SkyTilemap.HasTile(nextCellPos) && birdState.moveDirHistory.Count >= 3 && birdState.moveDirHistory[lastIndex] == birdState.moveDirHistory[lastIndex - 1] && birdState.moveDirHistory[lastIndex] == birdState.moveDirHistory[lastIndex - 2])
        {
            Debug.Log("chekeFly - if문 진입");
            birdState.moveDirHistory.Clear();

            while (!WallTilemap.HasTile(nextCellPos))
            {
                nextCellPos += offset;
                cnt++;
            }
            nextCellPos -= offset; // 확정된 맨 마지막 위치
            cnt -= 3; // 확정된 이동 횟수 (벽위치 + 처음 + 끝)


            DG.Tweening.Sequence seq = DOTween.Sequence();

            Vector3Int moveCellPos = nowCellPos + offset;
            // 처음
            seq.Append(transform.DOMove(groundTilemap.GetCellCenterWorld(moveCellPos), 0.25f).SetEase(Ease.InQuad))
                .AppendCallback(() => cameraState.updateCameraState(offset));
            while (cnt >= 0)
            {
                //Debug.Log("while에서 애니메이션 추가");
                moveCellPos += offset;
                seq.Append(transform.DOMove(groundTilemap.GetCellCenterWorld(moveCellPos), 0.15f).SetEase(Ease.Linear))
                    .AppendCallback(() => cameraState.updateCameraState(offset));
                cnt--;
            }
            // 마지막
            seq.Append(transform.DOMove(groundTilemap.GetCellCenterWorld(nextCellPos), 0.15f).SetEase(Ease.OutQuad))
                    .OnComplete(() =>
                    {
                        //Debug.Log("모든 애니메이션 재생 후 워프체크 호출 됨");
                        cameraState.updateCameraState(offset);
                        chekeWarp(nextCellPos, offset);
                    });

        }
        else
        {
            //Debug.Log("chekeFly - else 진입");
            chekeWarp(nextCellPos, offset);
        }
    }


    // 워프 + 해당 칸 벽 아님 =>워프
    void chekeWarp(Vector3Int nowCellPos, Vector3Int offset)
    {
        //Debug.Log("워프체크 호출됨");
        if (birdState.CheckWarp())
        {
            birdState.moveDirHistory.Clear();
            if (!WallTilemap.HasTile(nowCellPos + offset * 4))
            {
                gameObject.transform.position += offset * 4;
                for (int i = 0; i < 4; i++) cameraState.updateCameraState(offset);
            }
            moveEnd();
        }
        else
        {
            moveEnd();
        }
    }

    void moveEnd()
    {
        //Debug.Log("모든 체크 끝남, 무브엔드 호출 됨");
        // 지금 칸 하늘 => 다이
        Vector3Int nowCellPos = groundTilemap.WorldToCell(gameObject.transform.position);
        if (SkyTilemap.HasTile(nowCellPos))
        {
            birdState.moveDirHistory.Clear();
            Debug.Log("당신은 죽었습니다.");
        }
        isMoving = false;
    }


}