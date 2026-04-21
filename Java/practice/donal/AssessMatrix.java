import java.util.*;

public class AssessMatrix{
   private int row, col, choice;
   private int[][] arrayMatrix;
   Scanner sc =  new Scanner(System.in);

  ///////////////////////////// 
   public int[][] populate(){
      System.out.print("Enter rows: ");
      row = sc.nextInt();
      System.out.print("Enter column: ");
      col = sc.nextInt();
      
      arrayMatrix = new int[row][col];
      
      for(int i=0; i<row; i++){
         for(int j=0; j<col; j++){
            arrayMatrix[i][j] = sc.nextInt();
         }
      }
      
      menu();
      return arrayMatrix;
   }
   
   /////////////////////////////
   public void menu(){
   do{
      System.out.println("-----------MENU-----------");
      System.out.print("1. Increment a value\n2. Sort a row\n3. The range of every row\n4. Exit Menu\n");
      choice = sc.nextInt();
         switch(choice){
            case 1: 
               increment(arrayMatrix); break;
            case 2:
               sort(arrayMatrix); break;
            case 3:
               range(arrayMatrix); break;
            case 4:
               System.out.print("Exiting Menu....");
               break;
            default: break;
         }
      } while (choice != 4);
   }
   
   /////////////////////////////
   public void increment(int[][] arrayMatrix){
      System.out.print("Enter row: ");
      int r = sc.nextInt();
      System.out.print("Enter column: ");
      int c = sc.nextInt();
      
      arrayMatrix[r][c]++;
      
      for(int[] row : arrayMatrix){
         for(int element : row){
            System.out.printf("%d ", element);
         }
         System.out.println();
      }
   }
   
   /////////////////////////////
   public void sort(int[][] arrayMatrix){
      System.out.print("Enter row to sort: ");
      int r = sc.nextInt();
      
      Arrays.sort(arrayMatrix[r]);
      
      for(int[] row : arrayMatrix){
         for(int element : row){
            System.out.printf("%d ", element);
         }
         System.out.println();
      } 
   }
   
   /////////////////////////////
   public void range(int[][] arrayMatrix){
      for(int j=0; j<row; j++){
         Arrays.sort(arrayMatrix[j]);
      }
      
      for(int k=0; k<col; k++){
         int range = arrayMatrix[k][col-1] - arrayMatrix[k][0];
         System.out.println(range);
      }
   }
}