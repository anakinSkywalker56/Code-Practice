import java.util.*;

public class Child2 extends Parent{
   public void sort(){
      int[] arr = {1,4,2,3,5,7,8};
      Arrays.sort(arr);
      for(int element : arr){
         System.out.print(element);
      }
   }
}