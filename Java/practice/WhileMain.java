import java.util.*;

public class WhileMain{
   public static void main(String[]args){
      Scanner s = new Scanner(System.in);
      
      System.out.print("Pick activity: \n[1] while\n[2] do while\n");
      int in = s.nextInt();
      
      WhileLoops w = new WhileLoops(in);
      w.displayInput();
   }
}