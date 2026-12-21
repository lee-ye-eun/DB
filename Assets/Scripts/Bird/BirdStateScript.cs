using System.Collections.Generic;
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
    public List<moveDirection> moveTurnHistory = new List<moveDirection>();


}
