using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Camera thisCamera;
    public Camera mapCamera;
    public int cameraPosition = 2;
    public int horizon = 0;
    public int vertical = 0;

    public List<int> positionHistory = new List<int>();
    public int[] clearRecipe = { 12, 13, 14, 19, 24, 23, 22, 17, 12 };

    void Awake()
    {
        thisCamera = GetComponent<Camera>();
    }

    void Start()
    {
        horizon = 0;
        vertical = 0;
    }

    public void updateCameraState(Vector3Int movedir)
    {
        if (movedir == new Vector3Int(1, 0, 0))
        {
            horizon++;
        }
        else if (movedir == new Vector3Int(-1, 0, 0))
        {
            horizon--;
        }
        else if (movedir == new Vector3Int(0, 1, 0))
        {
            vertical++;
        }
        else if (movedir == new Vector3Int(0, -1, 0))
        {
            vertical--;
        }
        if (cameraPosition == 20 && horizon == 0 && vertical == 0)
        {
            mapCamera.enabled = true;
            thisCamera.enabled = false;
        }
        else
        {
            mapCamera.enabled = false;
            thisCamera.enabled = true;
        }


        Debug.Log($"horizon: {horizon}, vertical: {vertical}");
        OnMoveCamera();

    }

    public bool IsClear()
    {
        return clearRecipe.Length == positionHistory.Count && horizon == 0 && vertical == 0;
    }

    public void warpCameraState(Vector3Int offset)
    {
        horizon += offset.x;
        vertical += offset.y;
        for (int i = 0; i < 4; i++) {
            OnMoveCamera();
        }
    }

    private void AddPositionHistory(int pos)
    {
        if (clearRecipe[positionHistory.Count] != pos)
        {
            positionHistory.Clear();
            return;
        }
        positionHistory.Add(pos);
    }

    public void OnMoveCamera()
    {
        Debug.Log($"카메라 움직이기 호출  |  horizon: {horizon}, vertical: {vertical}");
        switch (horizon)
        {
            case >= 5:
                Debug.Log("카메라 오른쪽으로 이동");
                gameObject.transform.position += new Vector3(9f, 0, 0);
                horizon -= 9;
                cameraPosition++;
                AddPositionHistory(cameraPosition);
                break;
            case <= -5:
                Debug.Log("카메라 왼쪽으로 이동");
                gameObject.transform.position += new Vector3(-9f, 0, 0);
                horizon += 9;
                cameraPosition--;
                AddPositionHistory(cameraPosition);
                break;
        }

        switch (vertical)
        {
            case >= 5:
                Debug.Log("카메라 위로 이동");
                gameObject.transform.position += new Vector3(0, 9f, 0);
                vertical -= 9;
                if (cameraPosition >= 5) cameraPosition -= 5;
                AddPositionHistory(cameraPosition);
                break;
            case <= -5:
                Debug.Log("카메라 아래로 이동");
                gameObject.transform.position += new Vector3(0, -9f, 0);
                vertical += 9;
                if (cameraPosition <= 19) cameraPosition += 5;
                AddPositionHistory(cameraPosition);
                break;
        }
        Debug.Log($"카메라 움직이기 호출 종료  |  horizon: {horizon}, vertical: {vertical}");

    }

}
