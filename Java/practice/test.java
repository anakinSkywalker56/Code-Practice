import java.util.*;

public class test{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      int num = sc.nextInt();
      
      if (num > 3) 
         num = num + 13;
      else 
      if (num >= 3) 
         num = num + 15;
   }
}