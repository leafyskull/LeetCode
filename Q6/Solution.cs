public class Solution {
    public string Convert(string s, int numRows) {

        // If runRows is 1, just return the original string
        if (numRows == 1) return s;

        // 1 = down, -1 = up
        int direction = -1;

        Queue<char>[] rows = new Queue<char>[numRows];
        int currentRowIndex = 0;

        // Initialize all row queues
        for (int i = 0; i < numRows; i++)
        {
            rows[i] = new Queue<char>();
        }

        // Parse the input string, sort into rows
        for (int i = 0; i < s.Length; i++){
            // Add character to current row
            rows[currentRowIndex].Enqueue(s[i]);

            // If we hit the bottom, go back up
            // If we hit the top, go back down
            if (currentRowIndex == numRows - 1
                || currentRowIndex == 0){
                direction *= -1;
            }

            currentRowIndex += direction;
        }

        direction = -1;
        currentRowIndex = 0;
        string returnString = "";

        // Parse the rows, adding to returnString
        for (int i = 0; i < rows.Length; i++){
            while (rows[i].Count != 0){
                returnString += rows[i].Dequeue();
            }
        }

        return returnString;
    }
}