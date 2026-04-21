import java.util.Scanner;

public class MainMethod{
   public static void main(String[]args){
      Summary s = new Summary();
      Scanner sc = new Scanner(System.in);
      Odd o = new Odd();
            
      System.out.print("Enter Num 1: ");
      o.setNum1(sc.nextInt());
      System.out.print("\nEnter Num 2: ");
      o.setNum2(sc.nextInt());
    
      o.getMin();
      
      //populate array
      int[] numArray = new int[5];
      for(int i=0; i<5; i++){
         System.out.printf("Enter Num %d: ", i);
         numArray[i] = sc.nextInt();
      }
      
      for(int num : numArray){
         System.out.println(num);
      }
      
   }
}