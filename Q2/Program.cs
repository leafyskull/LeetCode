/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        
        ListNode l1Ptr = l1;
        ListNode l2Ptr = l2;
        ListNode currNode = new ListNode();
        ListNode nextNode = null;
        ListNode finalHead = currNode;

        while (l1Ptr != null && l2Ptr != null){
            currNode.val += l1Ptr.val + l2Ptr.val;
            nextNode = new ListNode();

            if (currNode.val >= 10){
                currNode.val %= 10;
                nextNode.val += 1;
            }

            currNode.next = nextNode;
            currNode = currNode.next;

            l1Ptr = l1Ptr.next;
            l2Ptr = l2Ptr.next;
        }

        while (l1Ptr != null){
            currNode.val += l1Ptr.val;
            nextNode = new ListNode();

            if (currNode.val >= 10){
                currNode.val %= 10;
                nextNode.val += 1;
            }

            currNode.next = nextNode;
            currNode = currNode.next;

            l1Ptr = l1Ptr.next;
        }

        while (l2Ptr != null){
            currNode.val += l2Ptr.val;
            nextNode = new ListNode();

            if (currNode.val >= 10){
                currNode.val %= 10;
                nextNode.val += 1;
            }

            currNode.next = nextNode;
            currNode = currNode.next;

            l2Ptr = l2Ptr.next;
        }

        // Remove very last node
        currNode = finalHead;
        while (currNode.next.next != null){
            currNode = currNode.next;
        }
        if (currNode.next.val == 0)
            currNode.next = null;


        return finalHead;
    }
}