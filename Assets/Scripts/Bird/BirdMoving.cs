using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;


public class BirdMoving : MonoBehaviour
{
    private bool isMoving = false;
    public Tilemap tilemap;


    void OnMove(InputValue value)
    {
        Vector3 input = value.Get<Vector3>();

        Vector3Int offset = Vector3Int.FloorToInt(input);
        Vector3Int cellPos = tilemap.WorldToCell(gameObject.transform.position + offset);

        tilemap.GetTile(cellPos);

        if ()
        {
            isMoving = true;
            gameObject.transform.position += input;
        }
        else
        {

            //구구구구구
        }

    }

}
