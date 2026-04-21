public class newMatrix{
   public static void main(String[]args){
      newMatrixBack nm = new newMatrixBack();
      
      int[][] m1 = nm.scan();
      int[][] m2 = nm.scan();
      
      nm.display(m1);
      nm.display(m2);
      nm.union(m1, m2);
   }
}