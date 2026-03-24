using System;
using UnityEngine;

public class InteractInputs : MonoBehaviour
{

    private InteractionMethod interactionMethod;
    private Vector3 worldPos;
    private Vector3 mousePos;


    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Interacting();
        }

    }

    private Vector2 MousePosition()
    {

        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 0;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        return worldPos;
    }

    private PuzzlePiece Inputs()
    {


        Vector2 origin = MousePosition();

            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right, 10f);

            if (hit.collider != null)
            {
                Debug.Log($"hit : {hit.transform.name}");

                if (!hit.transform.TryGetComponent(out PuzzlePieceInfo puzzlePieceInfo)) throw new Exception("no info");
                


                return puzzlePieceInfo.PuzzlePieces();
            }
            else
            {
                return null;
            }

      
    }

    private void Interacting()
    {
        PuzzlePieceInfo puzzlePieceInfo = Inputs();
        if (puzzlePieceInfo == null)
        {
            Debug.Log("PuzzlePiece is null");
            return;
        }
        if (puzzlePieceInfo.CurrentStat() == PuzzleStat.Unequiped)
        {
            //MoveToInventory(puzzlePieceInfo.PuzzlePieces().transform);
            puzzlePieceInfo.SetStat(PuzzleStat.Unused);
            interactionMethod = puzzlePieceInfo.InteractionMothod();
            return;
        }
        if (puzzlePieceInfo.CurrentStat() == PuzzleStat.Unused)
        {
          
            PuzzlePieceInfo puzzlePieceInfo2 = Inputs();
            if (puzzlePieceInfo == puzzlePieceInfo2)
            {
                Debug.Log("PuzzlePos Reset");
            }else
            {

            }
        }
      


    }

    private void Use(Transform t = null)
    {
        if (t == null) return;

        if (interactionMethod == InteractionMethod.Drag)
        {
            t.position = MousePosition();
        }
        if (interactionMethod == InteractionMethod.Click)
        {
            Debug.Log("no click logic yet");
        }
    }

    private void MoveToInventory(Transform transform)
    {
        // logic to move to inventory 
        Debug.Log($"PuzzlePiece In Inventory");

    }

    private void Checker(PuzzlePieceInfo puzzlePieceInfo)
    {
        if (puzzlePieceInfo.CurrentStat() == PuzzleStat.Used || puzzlePieceInfo.CurrentStat() == PuzzleStat.Unequiped)
        {
            Debug.Log($"Puzzle piece already used");
            return;
        }
    }

        

}
