using UnityEngine;

public class LineChecker : MonoBehaviour
{
    public int rowWidth = 10;      
    public float startX = -4.5f;   
    public float floorY = -4.0f;   
    public int totalRows = 10;     

    public void CheckAllRows()
    {
        
        for (int row = 0; row < totalRows; row++)
        {
            float currentY = floorY + row;

            if (IsRowFull(currentY))
            {
                ClearRow(currentY);
                DropBlocksAbove(currentY);
                row--; 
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
        
        GameObject[] allBlocks = GameObject.FindGameObjectsWithTag("BlockLocked");

        foreach (GameObject block in allBlocks)
        {
            
            if (block.transform.position.y > clearedY)
            {
                block.transform.position += Vector3.down;
            }
        }
    }
}