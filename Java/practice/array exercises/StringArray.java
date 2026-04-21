import java.util.*;

public class StringArray{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter String array size 1: ");
      int size1 = sc.nextInt();
      System.out.print("Enter String array size 2: ");
      int size2 = sc.nextInt();
      String name[][] = new String[size1][size2];
      
      System.out.println("Populate the array");
      
      
      for(int i=0; i<size1; i++){
         for(int j=0; j<size2; j++){
            System.out.printf("Enter String[%d][%d]", i,j);
            name[i][j] = sc.next();
         }
      }
      
      //Display the array
      for(int i=0; i<size1; i++){
         for(int j=0; j<size2; j++){
            System.out.printf("String[%d][%d] is: %s  \n", i,j, name[i][j]);
         }
         
      }
   }
}