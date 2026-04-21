import java.util.*;

public class modulo{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      String input = sc.nextLine();
      int var = (input.length()/2);
      
      // cleanup
       for(int x=0; x<input.length(); x++){
          char left = input.charAt(x);
          if(Character.isLetter(left) == true){
             System.out.print(Character.toUpperCase(left));
          }
       }
      
      // Palindrome
      for(int i=0; i<var; i++){
         char left = input.charAt(i);
         char right = input.charAt((input.length()-i)-1);
         System.out.println(left);
         
          if(left != right){
              System.out.println(" Not a Palindrome");
              return;
         }
      }
      System.out.println(" Palindrome");
   }
}
      // System.out.println("Hello Anakin");
      
      // possible use
      // isLetter()
      // charAt()
      // "String".length()
      // 
      
      
      // cleanup
      // erase punctuation
      // all caps
      // erase space
      
      
      // Palindrome
      // find out if odd or even (use /2)
      // compare elements in string array
      // stop code at last number if odd
      // i == (string.length()-i)
      // [0,1,2,3,4]
      // [4,3, ,1,0]
      // 
      // at least one false, return false
      
      
      // expected output:
      // Madam, I'm Adam
      // Palindrome
      
      // Bobs
      // Not a Palindrome