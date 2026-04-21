import java.util.*;

public class OneDimensional{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      int[] arr = new int[10];
      
      
      System.out.println("Enter 10 integers");
      
      for(int i=0; i<10; i++){
         arr[i] = sc.nextInt();
      }
      
      int count = 0;
      
      for(int j=0; j<10; j++){
         for(int k=9; k>0+j; k--){
            if(arr[j] == arr[k]){
               count++;
               break;
            }
         }
      }
      if(count == 0){
         System.out.println("No duplicates");
      }else{
         System.out.println("Duplicates found");
      }
   }
}