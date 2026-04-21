public class Largest{
   private int a,b,c;
   
   public Largest(int a, int b, int c){
      this.a = a;
      this.b = b;
      this.c = c;
   }
   public int getA(){
      return this.a;
   }
   public int getB(){
      return this.b;
   }
   public int getC(){
      return this.c;
   }

   public int scan(java.util.Scanner sc){
      System.out.print("Enter three numbers: ");
      int a = sc.nextInt();
      int b = sc.nextInt();
      int c = sc.nextInt();
      
      if(a>b && a>c){
         System.out.println("A is the largest");
         return a;
      }
      else if(b>a && b>c){
         System.out.println("B is the largest");
         return b;
      }
      else{
         System.out.println("C is the largest");
         return c;
      }
   }
}