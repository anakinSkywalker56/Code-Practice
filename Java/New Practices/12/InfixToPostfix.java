import java.util.*;

public class InfixToPostfix{

   int prec(char c){
      if(c == '^') 
         return 3;
      else if(c == '/' || c == '*')
         return 2;
      else if(c == '+' || c == '-')
         return 1;
      else  
         return -1;
   }
   
   public void postConvert(String s){
      Stack<Character> st = new Stack<>();
      StringBuilder result = new StringBuilder();
      
      for(int i=0; i < s.length(); i++){
         char c = s.charAt(i);
         
         if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
            result.append(c);
         else if (c == '(')
            st.push('(');
         else if (c == ')') {
            while (st.peek() != '(') {
               result.append(st.pop());
            }
            st.pop();
         }
         else {
            while (!st.isEmpty() && (prec(c) < prec(st.peek()) || prec(c) == prec(st.peek()))) {
               result.append(st.pop());
            }
            st.push(c);
         }
      }
      while (!st.isEmpty()) {
         
      }
   }
}