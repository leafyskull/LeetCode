public class CharToIndexLink{
    public char character;
    public int index;
    public CharToIndexLink(char character, int index){
        this.character = character;
        this.index = index;
    }
}

public class Solution {
    public int LengthOfLongestSubstring(string s) {
        
        string currentSubString = "";
        List<string> subStrings = new List<string>();
        List<CharToIndexLink> encounteredChars = new List<CharToIndexLink>();
        char currentChar;

        for (int i = 0; i < s.Length; i++){
            // if new character: add to substring
            currentChar = s[i];
            if(!ContainsChar(encounteredChars, currentChar)){
                currentSubString += currentChar;
                CharToIndexLink ctil = new CharToIndexLink(currentChar, i);
                encounteredChars.Add(ctil);
            } 
            // if already encountered character: start new substring, move ahead
            else{
                subStrings.Add(currentSubString);
                currentSubString = "";
                // Start over from one after the repeating character's first position
                i = FindIndexOfCharInCharToIndexLinkList(currentChar, encounteredChars);
                encounteredChars.Clear();
            }
        }
        if (currentSubString != "")
            subStrings.Add(currentSubString);

        // Find longest substring
        int maxLength = 0;
        for (int i = 0; i < subStrings.Count; i++){
            if (subStrings.ElementAt(i).Length > maxLength){
                maxLength = subStrings.ElementAt(i).Length;
            }
        }

        return maxLength;
    }

    public int FindIndexOfCharInCharToIndexLinkList(char character, List<CharToIndexLink> list){
        int index = -1;
        
        for (int i = 0; i < list.Count; i++){
            if (list.ElementAt(i).character == character){
                index = list.ElementAt(i).index;
            }
        }

        return index;
    }

    public bool ContainsChar(List<CharToIndexLink> list, char character){
        for (int i = 0; i < list.Count; i++){
            if (list.ElementAt(i).character == character)
                return true;
        }

        return false;
    }



}