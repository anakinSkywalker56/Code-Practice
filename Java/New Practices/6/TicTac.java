import java.util.*;

public class TicTac{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      boolean win = false;
      String winner = "x";
      int counter = 0;
      
      System.out.printf("""
      %d,%d,%d
      %d,%d,%d
      %d,%d,%d
      """,0,0,0,0,0,0,0,0,0);
      
      char[][] placeTile = new char[3][3];
      
      do{
         System.out.print("Enter tile [x/o]");
         char choice = sc.next().charAt(0);
         counter++;
         
         System.out.print("Enter tile position [row][col]");
         int row = sc.nextInt(), col = sc.nextInt();
      
         placeTile[row][col] = choice;
         
         if(placeTile[0][0] == 'x' && placeTile[0][1] == 'x' && placeTile[0][2] == 'x' || placeTile[1][0] == 'x' && placeTile[1][1] == 'x' && placeTile[1][2] == 'x' || placeTile[2][0] == 'x' && placeTile[2][1] == 'x' && placeTile[2][2] == 'x' || placeTile[0][0] == 'x' && placeTile[1][1] == 'x' && placeTile[2][2] == 'x' || placeTile[2][0] == 'x' && placeTile[1][1] == 'x' && placeTile[0][2] == 'x'){
            win = true;
         }
         if(placeTile[0][0] == 'o' && placeTile[0][1] == 'o' && placeTile[0][2] == 'o' || placeTile[1][0] == 'o' && placeTile[1][1] == 'o' && placeTile[1][2] == 'o' || placeTile[2][0] == 'o' && placeTile[2][1] == 'o' && placeTile[2][2] == 'o' || placeTile[0][0] == 'o' && placeTile[1][1] == 'o' && placeTile[2][2] == 'o' || placeTile[2][0] == 'o' && placeTile[1][1] == 'o' && placeTile[0][2] == 'o'){
            win = true;
            winner = "o";
         }
         if (win == false && counter == 9){
            winner = "draw";
         }
         
         for(char[] chars: placeTile){
            for(char newChars: chars){
               System.out.print(" " + newChars);
            }
            System.out.println();
         }
         System.out.println(counter);
      } while (counter != 9);
      
      System.out.printf("\nWinner is: %s", winner);
      
   }
}