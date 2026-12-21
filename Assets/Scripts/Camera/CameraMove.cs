using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public int horizon = 0;
    public int vertical = 0;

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

        Debug.Log($"horizon: {horizon}, vertical: {vertical}");
        OnMoveCamera();

    }

    public void OnMoveCamera()
    {
        Debug.Log($"카메라 움직이기 호출  |  horizon: {horizon}, vertical: {vertical}");
        switch (horizon)
        {
            case >= 5:
                Debug.Log("카메라 오른쪽으로 이동");
                gameObject.transform.position += new UnityEngine.Vector3(9f, 0, 0);
                horizon = -4;
                break;
            case <= -5:
                Debug.Log("카메라 왼쪽으로 이동");
                gameObject.transform.position += new UnityEngine.Vector3(-9f, 0, 0);
                horizon = 4;
                break;
        }

        switch (vertical)
        {
            case >= 5:
                Debug.Log("카메라 위로 이동");
                gameObject.transform.position += new UnityEngine.Vector3(0, 9f, 0);
                vertical = -4;
                break;
            case <= -5:
                Debug.Log("카메라 아래로 이동");
                gameObject.transform.position += new UnityEngine.Vector3(0, -9f, 0);
                vertical = 4;
                break;
        }
        Debug.Log($"카메라 움직이기 호출 종료  |  horizon: {horizon}, vertical: {vertical}");

    }

}
