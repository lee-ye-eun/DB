using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using DG.Tweening;
using System;
using System.Linq;
using Unity.VisualScripting;
using Unity.Collections;
using System.Collections.Generic;
using System.Net.Sockets;


public class BirdMoving : MonoBehaviour
{
    private int beforeFlyCamera = -1;
    private bool isMoving = false;

    public Tilemap groundTilemap;
    public Tilemap WallTilemap;
    public Tilemap SkyTilemap;
    public Tilemap SpawnPoint;

    public List<Tile> doorTiles;
    public List<Tile> wallTiles;

    public GameObject camera;

    public BirdStateScript birdState;
    private CameraMove cameraState;
    private BirdAnimation birdAnimation;
    private SpriteRenderer birdSprite;

    public List<Vector3Int> spawnPosition = new List<Vector3Int> {
    new Vector3Int(-20, 1, 0), new Vector3Int(-9, 1, 0), new Vector3Int(0, -1, 0), new Vector3Int(13, 1, 0), new Vector3Int(22, 1, 0),
    new Vector3Int(-16, -11, 0), new Vector3Int(-8, -9, 0), new Vector3Int(0, -6, 0), new Vector3Int(10, -10, 0), new Vector3Int(20, -13, 0),
    new Vector3Int(-16, -18, 0), new Vector3Int(-5, -19, 0), new Vector3Int(0, -19, 0), new Vector3Int(9, -19, 0), new Vector3Int(16, -20, 0),
    new Vector3Int(-18, -28, 0), new Vector3Int(-9, -27, 0), new Vector3Int(-2, -28, 0), new Vector3Int(9, -28, 0), new Vector3Int(17, -28, 0),
    new Vector3Int(-18, -37, 0), new Vector3Int(-18, -37, 0), new Vector3Int(-1, -37, 0), new Vector3Int(9, -37, 0), new Vector3Int(19, -37, 0) };

    public AudioClip flyClip;
    public AudioClip teleportClip;
    public AudioClip deadClip;

    void Start()
    {
        birdState = GetComponent<BirdStateScript>();
        cameraState = camera.GetComponent<CameraMove>();
        birdAnimation = GetComponent<BirdAnimation>();
        birdSprite = GetComponent<SpriteRenderer>();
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
            beforeFlyCamera = cameraState.cameraPosition;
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
            birdAnimation.Move(offset);

            // 일반 이동
            // Debug.Log(groundTilemap.GetCellCenterWorld(cellPos));
            transform.DOMove(groundTilemap.GetCellCenterWorld(cellPos), 0.08f).SetEase(Ease.InExpo)
                .OnComplete(() => { chekeFly(cellPos, offset); });
            // Debug.Log(groundTilemap.GetCellCenterWorld(cellPos));

        }

        // 특수 벽일 시 특수 패턴(부수기) / 0~3까지(부서지기)
        if (wallTiles.Contains(WallTilemap.GetTile(cellPos)))
        {
            birdAnimation.SetHit();
            birdAnimation.Move(offset);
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
            birdAnimation.SetHit();
            birdAnimation.Move(offset);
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
        //Debug.Log("chekeFly 호출 됨");

        int lastIndex = birdState.moveDirHistory.Count - 1;
        Vector3Int nextCellPos = nowCellPos + offset;
        int cnt = 0;

        // 현재칸 하늘 + 날기 커멘드 => 난다~(벽까지)
        if (SkyTilemap.HasTile(nowCellPos) && birdState.moveDirHistory.Count > 2 && birdState.moveDirHistory[lastIndex] == birdState.moveDirHistory[lastIndex - 1] && birdState.moveDirHistory[lastIndex] == birdState.moveDirHistory[lastIndex - 2])
        {
            Debug.Log("chekeFly - if문 진입");
            birdState.moveDirHistory.Clear();
            //날기 전 카메라 위치 저장
            beforeFlyCamera = cameraState.cameraPosition;


            while (!WallTilemap.HasTile(nextCellPos))
            {
                nextCellPos += offset;
                cnt++;
            }
            nextCellPos -= offset; // 확정된 맨 마지막 위치
            cnt -= 3; // 확정된 이동 횟수 (벽위치 + 처음 + 끝)


            DG.Tweening.Sequence seq = DOTween.Sequence();

            Vector3Int moveCellPos = nowCellPos + offset;
            birdAnimation.SetFly(true);
            SoundManager.Instance.PlaySfx(flyClip);
            // 처음
            seq.Append(transform.DOMove(groundTilemap.GetCellCenterWorld(moveCellPos), 0.25f).SetEase(Ease.InQuad))
                .AppendCallback(() => cameraState.updateCameraState(offset));
            while (cnt >= 0)
            {
                Debug.Log("while에서 애니메이션 추가");
                moveCellPos += offset;
                seq.Append(transform.DOMove(groundTilemap.GetCellCenterWorld(moveCellPos), 0.15f).SetEase(Ease.Linear))
                    .AppendCallback(() => cameraState.updateCameraState(offset));
                cnt--;
            }
            // 마지막
            seq.Append(transform.DOMove(groundTilemap.GetCellCenterWorld(nextCellPos), 0.15f).SetEase(Ease.OutQuad))
                    .OnComplete(() =>
                    {
                        Debug.Log("모든 애니메이션 재생 후 워프체크 호출 됨");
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

    void clearFly()
    {

    }


    // 워프 + 해당 칸 벽 아님 =>워프
    void chekeWarp(Vector3Int nowCellPos, Vector3Int offset)
    {
        //Debug.Log("워프체크 호출됨");
        if (birdState.CheckWarp())
        {
            birdState.moveDirHistory.Clear();
            if (!WallTilemap.HasTile(Vector3Int.FloorToInt(gameObject.transform.position) + offset * 4))
            {
                gameObject.transform.position += offset * 4;
                for (int i = 0; i < 4; i++) cameraState.updateCameraState(offset);

                SoundManager.Instance.PlaySfx(teleportClip);
                beforeFlyCamera = cameraState.cameraPosition;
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
            Debug.Log("당신은 죽었습니다.");
            birdState.moveDirHistory.Clear();
            SoundManager.Instance.PlaySfx(deadClip);

            DOVirtual.DelayedCall(0.3f, () =>
            {
                Debug.Log("부활까지 0.5초 딜레이");
                if (beforeFlyCamera > -1)
                {
                    cameraState.warpCameraState(spawnPosition[beforeFlyCamera] - nowCellPos);
                    gameObject.transform.position = groundTilemap.WorldToCell(spawnPosition[beforeFlyCamera]) + new Vector3(0.5f, 0.5f, 0);
                }
                else
                {
                    cameraState.warpCameraState(spawnPosition[cameraState.cameraPosition] - nowCellPos);
                    gameObject.transform.position = groundTilemap.WorldToCell(spawnPosition[cameraState.cameraPosition]) + new Vector3(0.5f, 0.5f, 0);
                }

                birdSprite.DOFade(0f, 0.1f)
                    .SetLoops(8, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine)
                    .OnComplete(() => birdSprite.color = Color.white);
            });

        }

        beforeFlyCamera = -1;
        isMoving = false;
        birdAnimation.SetFly(false);

        if (cameraState.IsClear())
        {
            clearFly();
        }
    }


}