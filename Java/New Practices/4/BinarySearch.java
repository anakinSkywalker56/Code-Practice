import java.util.*;
/*
   Testing Binary Search
*/
public class BinarySearch{
   public static void main(String[]args){
      ArrayList<Integer> myList = new ArrayList<>();
      int target = 7;

         myList.add(4);
         myList.add(2);
         myList.add(7);
         myList.add(10);
         myList.add(24);
         myList.add(1);
         myList.add(0);
         myList.add(50);
         myList.add(48);
         
         Collections.sort(myList);
      
       int index = Collections.binarySearch(myList, target);
       
       if(index <= -1) {
         System.out.println(target + " not found!");
       } else {
         System.out.println("Element found at index: " + index);
       }
       for(int num: myList){
         System.out.print(num + " ");
       }
   }
}