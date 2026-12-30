public class Solution {
    public void MoveZeroes(int[] nums) {

        int slowPointer=0;
        int temp;



        for (int i= 0 ; i<=nums.Length-1;i++){
         if (nums[i]!=0){
            temp =nums[i] ;
            nums[slowPointer]= temp;
            slowPointer++;
            }
        


        }
        while(slowPointer<nums.Length ){
            nums[slowPointer]= 0;
            slowPointer++;
        } 



        
        
    }
}