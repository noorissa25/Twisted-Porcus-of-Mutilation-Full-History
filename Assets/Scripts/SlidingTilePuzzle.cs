using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class SlidingTilePuzzle : MonoBehaviour
{
    public Button[] tiles; //stores the eight tiles 
    public GameObject emptyTile; //empty space
    private int emptyPosition = 8; //bottom right starts empty
    private bool isShuffling = false; //tracks if the puzzle is being shuffled
    public Action OnPuzzleSolved; //notifies other scripts when the puzzle is completed
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (tiles.Length != 8)
        {
            Debug.LogWarning("The sliding puzzle needs eight tiles.");
            return;
        }
        for (int i = 0; i < tiles.Length; i++) //connect each tile button to its click function
        {
            Button tile = tiles[i];
            tile.onClick.AddListener(() => MoveTile(tile));
        }
        ShuffleTiles(); //shuffle the tiles when the puzzle starts
    }
    void MoveTile(Button tile)
    {
        int tilePosition = tile.transform.GetSiblingIndex(); //ger the tile's curr grid pos
        int row = tilePosition / 3;
        int column = tilePosition % 3;
        int emptyRow = emptyPosition / 3;
        int emptyColumn = emptyPosition % 3;

        if (Mathf.Abs(row-emptyRow) + Mathf.Abs(column-emptyColumn) != 1)
        return; //only allow tiles directly beside the empty space to move
        if (tilePosition < emptyPosition)
        {
            emptyTile.transform.SetSiblingIndex(tilePosition);
            tile.transform.SetSiblingIndex(emptyPosition); //swap tile and empty spaces in the grid
            
        }
        else
        {
            tile.transform.SetSiblingIndex(emptyPosition);
            emptyTile.transform.SetSiblingIndex(tilePosition);
             //swap tile and empty spaces in the grid
    
        }
        
        emptyPosition = tilePosition; //update the empty pos
        if (!isShuffling && isPuzzleSolved())
        {
            Debug.Log("Puzzle Solved! The chest can now open.");
            OnPuzzleSolved?.Invoke(); //notify the chest that the puzzle is solved
        }
    }
    void ShuffleTiles()
    {   isShuffling = true; //begin shuffling
        for (int i = 0; i < 30; i++) //shuffle by 30 valid moves
        {
            List<Button> validTiles = new List<Button>(); //stores tiles that can move
            foreach(Button tile in tiles) //finad all tiles next to the empty space
            {
                int tilePosition = tile.transform.GetSiblingIndex();
                int row = tilePosition / 3;
                int column = tilePosition % 3;
                int emptyRow = emptyPosition / 3;
                int emptyColumn = emptyPosition % 3;
                if (Mathf.Abs(row-emptyRow) + Mathf.Abs(column-emptyColumn) == 1)
                {
                    validTiles.Add(tile); //add valid tiles to the list
                }
            }
            int randomIndex = UnityEngine.Random.Range(0, validTiles.Count); //randomly slect one of the valid tiles
            MoveTile(validTiles[randomIndex]);
        }
        isShuffling = false; //suffle complete
    }
        bool isPuzzleSolved()
        {
            for (int i = 0; i < tiles.Length; i++) ///check all eight tiles are in their correct positions
            {
                if (tiles[i].transform.GetSiblingIndex() != i)
                {
                    return false; //at least one tile is in the wrong pos
                }
            }
            return emptyTile.transform.GetSiblingIndex() == 8; //empty space must be last
        }
    }

