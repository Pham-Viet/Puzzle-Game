using UnityEngine;
public class Tile : MonoBehaviour
{
    public int Number;
    public Vector2Int CurrentPos;
    public void Init(int number, Vector2Int pos)
    {
        Number = number;
        CurrentPos = pos;
    }
}