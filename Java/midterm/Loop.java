import java.util.*;

public class Loop{
   public static void main(String[]args){
      System.out.print("Enter number of loops: ");
      Scanner sc = new Scanner(System.in);
      int a = sc.nextInt();
      //       =5  5>=0?
      for(int j=a; j>=0; j--){
      // 0 1 2 3 4 5 
      // 1 2 3 4 5 6
      //          =6  6<=5?
         for(int i=j; i>=0; i--){
            System.out.print("* ");
         }
         System.out.println("");
      }
      // ni exit na siya ari nga code
      // ayy wla nmn ni ari code out nako
   }
}