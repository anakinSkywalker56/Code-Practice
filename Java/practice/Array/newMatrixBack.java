public class newMatrixBack{
   private java.util.Scanner sc = new java.util.Scanner(System.in);
   int[][] matrix = new int[0][0];
   int row, col;
   static int a = 1;
   
   public int[][] scan(){
      System.out.print("Enter row: ");
      row = sc.nextInt();
      System.out.print("Enter col: ");
      col = sc.nextInt();
      
      int[][] matrix = new int[row][col];
      
      for(int i=0; i<row; i++){
         for(int j=0; j<col; j++){
            System.out.printf("Enter matrix[%d][%d]: ", i,j);
            matrix[i][j] = sc.nextInt();
         }
      }
      
      
      return matrix;
      
   }
   public void union(int[][] m1, int[][] m2){
      System.out.println("\n\nUnion: ");
      for(int[] row: m1){
         for(int element: row){
            System.out.printf("%d ", element);
         }
      }      
      for(int[] row: m2){
         for(int element: row){
            if(isNotRepeat(element, m1)){
               System.out.print(element + " ");
            }
         }
      }
   }
   
   // public void union2(int[][] m1, int[][] m2){
//       for()
//    }
   public boolean isNotRepeat(int element, int[][] m1){
      for(int i=0; i<row; i++){
         for(int j=0; j<col; j++){
            if(m1[i][j] == element) return false;
         }
      }
      return true;
   }
   public void display(int[][] matrix){
      System.out.printf("\nMatrix %d: \n", a);
      a++;
      for(int i=0; i<row; i++){
         for(int j=0; j<col; j++){
            System.out.print(matrix[i][j] + " ");
         }
         System.out.println();
      }
      System.out.println();
   }
}