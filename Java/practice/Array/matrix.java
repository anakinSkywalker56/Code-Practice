import java.util.*;

public class matrix{
   private int input, row, col;
   private int[][] matrixArray = new int[0][0];
   
   public matrix(int input){
      this.input = input;
   }
   public int[][] scan(){
      Scanner sc = new Scanner(System.in);
      
      
      
      System.out.print("Enter row: ");
      row = sc.nextInt();
      System.out.print("Enter column: ");
      col = sc.nextInt();
      int[][] matrixArray = new int[row][col];
      
      for(int i=0; i<row; i++){
         for(int j=0; j<col; j++){    
            System.out.print("Enter Matrix: ");       
            matrixArray[i][j] = sc.nextInt();     
         }
      } 
      
      
      return matrixArray;
   }
   public int[][] calc(int[][] matrix1, int[][] matrix2){
      int[][] ans = new int[row][col];
      for(int a=0; a<row; a++){
         for(int b=0; b<col; b++){
            ans[a][b] = matrix1[a][b] * matrix2[a][b];
         }
      }
      return ans;
   }
   public void display(int[][] matrixArray){
      for(int[] x : matrixArray){
         for(int y : x){
            System.out.printf("%d ", y);
         }
         System.out.println();
      }
   }
   public void even(int[][] matrixArray){
      for(int[] x : matrixArray){
         for(int y : x){
            if(y%2 == 0){
               System.out.printf("%d ", y);
            }
         }
      }
   }
   public void center(int[][] matrixArray){
      for(int i=0; i<row; i++){
         if(col%2 == 1){
            System.out.printf("%d ", matrixArray[i][col/2]);
         }
         System.out.println(); 
      } 
   }
   public void intersection(int[][] m1, int[][]m2){
        
      for(int a=0; a<row; a++){
         for(int b=0; b<col; b++){
            
            for(int i=0; i<row; i++){
               for(int j=0; j<col; j++){
                  if(m1[a][b] == m2[i][j]){
                     System.out.printf("%d ", m1[a][b]);
                  } 
                  
               }
            }        
         }
      }
   }
   public void union(int[][] m1, int[][]m2){
        
      for(int a=0; a<row; a++){
         for(int b=0; b<col; b++){
            int[][] m3 = new int[row][col];
            for(int i=0; i<row; i++){
               for(int j=0; j<col; j++){
                  if(m1[a][b] == m2[i][j]){
                     System.out.print("");
                     m3[a][b] = m2[a][b] - m2[i][j];
                     //System.out.printf("\n%d ", m1[0][2]);
                  } else {
                     
                  }
            
               }
            }
            System.out.printf("%d ", m1[a][b]);     
            //System.out.printf("%d ", m3[a][b]);     
         }
         
      }
   }
}