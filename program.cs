public class Solution {
    public ListNode MiddleNode(ListNode head) {
        ListNode current = head;
        ListNode temp = head;
        int len =0;
        
        while(current != null){
            ++len;
            current = current.next;
        }
        current = head;
        int i=0;
        while(i < (len/2)){
            temp = current.next;
            current.next = null;
            current = temp;
            ++i;
       }

       return temp;

    }
}
