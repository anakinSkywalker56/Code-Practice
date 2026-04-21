import java.util.*;

public class ArrayFunctions{  
   //numeric sort
   public static void NumericSort(){
      Scanner sc = new Scanner(System.in);
      int numArr[] = new int[5];
      
      System.out.println("Enter Numeric values:");
      for(int i=0;i<numArr.length;i++){ 
         System.out.printf("Value[%d]",i);
         numArr[i] = sc.nextInt();
      }
      for(int i=0;i<numArr.length-1; i++){
         for(int j=0;j<numArr.length-1;j++){
            if(numArr[j] > numArr[j+1]){
               int temp = numArr[j];
               numArr[j]= numArr[j+1];
               numArr[j+1]= temp;
            }
         }
      }
      System.out.println("The sorted numbers are: ");
      for(int i=0;i<numArr.length;i++){
         System.out.printf("%d ", numArr[i]);
      }
   }
      
      
}
  