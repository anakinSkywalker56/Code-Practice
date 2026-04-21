import java.util.*;

public class TestStringBuilder{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter first string: ");
      String s1 = sc.next();
      System.out.print("Enter second string: ");
      String s2 = sc.next();
      System.out.print("Enter key: ");
      String key = sc.next();
      
      StringBuilder sb = new StringBuilder();
      
      sb.append(s1.substring(s1.indexOf(key), s1.length()));
      sb.append(s2.substring(s2.indexOf(key), s2.length()));
      System.out.println(sb);
   }
}