import java.lang.*;
import java.util.*;

public class StringBuilderrrr{
   public static void main(String[]args){
      StringBuilder sb = new StringBuilder();
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter a string for sb: ");
      String input = sc.next();
      sb.append(input);
      
      // System.out.print("Enter a string for sb: ");
      String input2 = sc.next();
      sb.append(input2);
      
      System.out.println(sb);
      int length = sb.length();
      //System.out.println(sb + " " + length);
      sb.insert(length, input);
      //System.out.println(sb);
      sb.delete(0, input.length());
      System.out.println(sb);
      
      
   }
}