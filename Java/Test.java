import java.util.*;

public class Test{
   public static void main(String[]args){
   
      Scanner sc = new Scanner(System.in);
      int input, output, adder, finalOut;
      
      System.out.print("Enter value of the first term: ");
      
      input = sc.nextInt();
      int byTwo = 0;
      int increment = 1;     
      
      
        
      for(int i=0; i<7; i++){
         byTwo +=2;
         output = increment+byTwo;
         increment = output;
         adder = increment-byTwo;
         finalOut = input+adder;
         input = finalOut;
         System.out.printf("%d ", finalOut);
      }
   }
}