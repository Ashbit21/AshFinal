using UnityEngine;

public class LineChecker : MonoBehaviour
{
    public int rowWidth = 10;      // How many blocks fit across the screen
    public float startX = -4.5f;   // Leftmost block X position
    public float floorY = -4.0f;   // Bottom row Y position
    public int totalRows = 10;     // How high the stack can go

    public void CheckAllRows()
    {
        // Loop through every row from bottom to top
        for (int row = 0; row < totalRows; row++)
        {
            float currentY = floorY + row;

            if (IsRowFull(currentY))
            {
                ClearRow(currentY);
                DropBlocksAbove(currentY);
                row--; // Check this same row again since new blocks dropped into it
            }
        }
    }

    bool IsRowFull(float y)
    {
        int blocksFound = 0;

        // Check every spot from left to right on this row
        for (int i = 0; i < rowWidth; i++)
        {
            float checkX = startX + i;
            RaycastHit2D hit = Physics2D.Raycast(new Vector2(checkX, y), Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("BlockLocked"))
            {
                blocksFound++;
            }
        }

        // Return true if all 10 spots had a block
        return blocksFound >= rowWidth;
    }

    void ClearRow(float y)
    {
        for (int i = 0; i < rowWidth; i++)
        {
            float checkX = startX + i;
            RaycastHit2D hit = Physics2D.Raycast(new Vector2(checkX, y), Vector2.zero);

            if (hit.collider != null)
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }

    void DropBlocksAbove(float clearedY)
    {
        // Find every locked block in the game
        GameObject[] allBlocks = GameObject.FindGameObjectsWithTag("BlockLocked");

        foreach (GameObject block in allBlocks)
        {
            // If the block is higher than the row we just cleared, move it down 1 unit
            if (block.transform.position.y > clearedY)
            {
                block.transform.position += Vector3.down;
            }
        }
    }
}