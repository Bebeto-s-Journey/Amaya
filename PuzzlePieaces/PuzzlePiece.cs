using System;
using UnityEngine;

public enum PuzzleStat
{
    Unequiped,
    Unused,
    Used
}
public enum PuzzleType
{
    ToOpen,
}
public enum InteractionMethod
{
    Drag,
    Click
}

interface PuzzlePieceInfo
{
    public void Trigger_OnUsed_PuzzzlePiece();
    public PuzzleStat CurrentStat();
    public void SetStat(PuzzleStat ppstat);
    public PuzzleType Type();
    public PuzzlePiece PuzzlePieces();
    public InteractionMethod InteractionMothod();
}

public class PuzzlePiece : MonoBehaviour, PuzzlePieceInfo
{
    public PuzzleStat puzzleStat;
    public InteractionMethod interactionMethod;
    public PuzzleType type;
    public EventHandler OnUsed;


    public PuzzleStat CurrentStat()
    {
        return puzzleStat;
    }
    public PuzzleType Type()
    {
        return type;
    }

    public void Trigger_OnUsed_PuzzzlePiece()
    {
        OnUsed?.Invoke(this, EventArgs.Empty);
    }
   
    private void Equipted()
    {
        puzzleStat = PuzzleStat.Unused;


    }

    public PuzzlePiece PuzzlePieces()
    {
        return this;
    }

    public InteractionMethod InteractionMothod()
    {
        return interactionMethod;
    }

    public void SetStat(PuzzleStat pstat)
    {
        puzzleStat = pstat;
    }
}
