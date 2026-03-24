using UnityEngine;

public enum InteractivePuzzlePieceType
{
    Door, 

}

public class InteractivePuzzlePiece : MonoBehaviour
{
    public InteractivePuzzlePieceType iPPieceType;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PuzzlePieceInfo puzzlePieceInfo) == false) { Debug.Log($"Non puzzle piece found in {collision.name}"); return; }

        if (puzzlePieceInfo.CurrentStat() == PuzzleStat.Unused && puzzlePieceInfo.Type() == PuzzleType.ToOpen)
        {
            Interact();
        }

    }

    private void Interact()
    {
        transform.gameObject.SetActive(false);
    }
}
