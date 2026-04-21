import java.util.*;

public class Diamond{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter size: ");
      int size = sc.nextInt();
      int diamond = 0;
      int col = 0;
      int odd = 1;
      int space = size;
      int keep = 0;
      
      while(diamond < size){
         while(space > diamond){
            System.out.print(" ");
            space--;
         }
         while(col < odd){
            System.out.print("*");
            col++;
            keep = odd;
         }
         space = size;
         keep = odd;
         odd+=2;
         col = 0;
         System.out.println();
         diamond++;
      }
      odd = 0;
      
      //System.out.println(keep);
      int newKeep = keep-2;
      
       while(newKeep > ){
          while(){
             System.out.print(" ");
             
          }
          while(){
             System.out.print("*");
             
          }
          
       }
      
   }
}