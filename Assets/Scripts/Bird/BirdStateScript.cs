using System.Collections.Generic;
using Unity.InferenceEngine.Tokenization.Normalizers;
using Unity.InferenceEngine.Tokenization.Truncators;
using UnityEngine;

public class BirdStateScript : MonoBehaviour
{
    public enum moveDirection
    {
        None,
        Up,
        Down,
        Left,
        Right,

    }
    public List<moveDirection> moveDirHistory = new List<moveDirection>();

    public moveDirection[][] warpRecipe = {
        new moveDirection[] { moveDirection.Right, moveDirection.Up, moveDirection.Left, moveDirection.Down },
        new moveDirection[] { moveDirection.Right, moveDirection.Down, moveDirection.Left, moveDirection.Up }
        };

    public void AppendMoveDir(moveDirection direction)
    {
        moveDirHistory.Add(direction);
    }

    public bool CheckWarp()
    {
        if (moveDirHistory.Count <= 7) return false;

        int lastIndex = moveDirHistory.Count - 1;

        for (int i = 0; i < 4; i++)
        {
            if (moveDirHistory[lastIndex] == warpRecipe[0][i % 4] && moveDirHistory[lastIndex - 1] == warpRecipe[0][i % 4]
            && moveDirHistory[lastIndex - 2] == warpRecipe[0][(i + 1) % 4] && moveDirHistory[lastIndex - 3] == warpRecipe[0][(i + 1) % 4]
            && moveDirHistory[lastIndex - 4] == warpRecipe[0][(i + 2) % 4] && moveDirHistory[lastIndex - 5] == warpRecipe[0][(i + 2) % 4]
            && moveDirHistory[lastIndex - 6] == warpRecipe[0][(i + 3) % 4] && moveDirHistory[lastIndex - 7] == warpRecipe[0][(i + 3) % 4])
            {
                moveDirHistory.Clear();
                return true;
            }
        }

        for (int i = 0; i < 4; i++)
        {
            if (moveDirHistory[lastIndex] == warpRecipe[1][i % 4] && moveDirHistory[lastIndex - 1] == warpRecipe[1][i % 4]
            && moveDirHistory[lastIndex - 2] == warpRecipe[1][(i + 1) % 4] && moveDirHistory[lastIndex - 3] == warpRecipe[1][(i + 1) % 4]
            && moveDirHistory[lastIndex - 4] == warpRecipe[1][(i + 2) % 4] && moveDirHistory[lastIndex - 5] == warpRecipe[1][(i + 2) % 4]
            && moveDirHistory[lastIndex - 6] == warpRecipe[1][(i + 3) % 4] && moveDirHistory[lastIndex - 7] == warpRecipe[1][(i + 3) % 4])
            {
                moveDirHistory.Clear();
                return true;
            }
        }

        return false;
    }

}
